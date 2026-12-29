using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using IC.Application.DTOs.User;
using IC.Application.RepositoryContracts.Query;
using IC.Infrastructure.Persistence.DBContext;

namespace IC.Infrastructure.Repositories.Query
{
    public class UserQueries : IUserQueries
    {
        private const string USER_COLUMNS = "u.Id, u.ExternalId, u.Email, u.DisplayName, u.IsActive, u.CreatedAt, u.UpdatedAt";

        private const string LIST_FILTER = @"
                WHERE (@IncludeInactive = 1 OR u.IsActive = 1)
                  AND (@Search IS NULL OR u.Email LIKE @Search OR u.DisplayName LIKE @Search)";

        private readonly DapperContext _context;

        public UserQueries(DapperContext context)
        {
            _context = context
                ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            string sql = $@"
                SELECT {USER_COLUMNS}
                FROM [rbac].[User] u
                WHERE u.Id = @Id;

                SELECT r.Id AS RoleId, r.Name, r.Rank, ur.AssignedAt
                FROM [rbac].[UserRole] ur
                INNER JOIN [rbac].[Role] r ON r.Id = ur.RoleId
                WHERE ur.UserId = @Id
                ORDER BY r.Rank;";

            CommandDefinition command = new(sql, new { Id = id }, cancellationToken: cancellationToken);

            using SqlMapper.GridReader reader = await connection.QueryMultipleAsync(command);

            UserDto user = await reader.ReadFirstOrDefaultAsync<UserDto>();

            if (user is null)
            {
                return null;
            }

            user.Roles = [.. await reader.ReadAsync<UserRoleDto>()];

            return user;
        }

        public async Task<IReadOnlyList<UserListItemDto>> GetPagedAsync(UserQueryFilter filter, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            string sql = $@"
                SELECT u.Id, u.Email, u.DisplayName, u.IsActive,
                    (
                        SELECT STRING_AGG(r.Name, ',') WITHIN GROUP (ORDER BY r.Rank)
                        FROM [rbac].[UserRole] ur
                        INNER JOIN [rbac].[Role] r ON r.Id = ur.RoleId
                        WHERE ur.UserId = u.Id
                    ) AS RoleNames
                FROM [rbac].[User] u
                {LIST_FILTER}
                ORDER BY u.DisplayName
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            CommandDefinition command = new(sql, BuildListParameters(filter), cancellationToken: cancellationToken);

            IEnumerable<UserListRow> rows = await connection.QueryAsync<UserListRow>(command);

            return
            [
                .. rows.Select(row => new UserListItemDto
                {
                    Id = row.Id,
                    Email = row.Email,
                    DisplayName = row.DisplayName,
                    IsActive = row.IsActive,
                    Roles = string.IsNullOrEmpty(row.RoleNames)
                        ? []
                        : row.RoleNames.Split(',')
                })
            ];
        }

        public async Task<int> CountAsync(UserQueryFilter filter, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            string sql = $@"
                SELECT COUNT(1)
                FROM [rbac].[User] u
                {LIST_FILTER};";

            CommandDefinition command = new(sql, BuildListParameters(filter), cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<int>(command);
        }

        public async Task<Guid?> GetIdByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            const string SQL = @"
                SELECT TOP (1) u.Id
                FROM [rbac].[User] u
                WHERE u.ExternalId = @ExternalId;";

            CommandDefinition command = new(SQL, new { ExternalId = externalId }, cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<Guid?>(command);
        }

        public async Task<bool> EmailExistsAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken = default)
        {
            const string SQL = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM [rbac].[User] u
                    WHERE u.Email = @Email
                      AND (@ExcludeUserId IS NULL OR u.Id <> @ExcludeUserId)
                ) THEN 1 ELSE 0 END;";

            return await ExistsAsync(SQL, new { Email = email, ExcludeUserId = excludeUserId }, cancellationToken);
        }

        public async Task<bool> ExternalIdExistsAsync(string externalId, Guid? excludeUserId, CancellationToken cancellationToken = default)
        {
            const string SQL = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM [rbac].[User] u
                    WHERE u.ExternalId = @ExternalId
                      AND (@ExcludeUserId IS NULL OR u.Id <> @ExcludeUserId)
                ) THEN 1 ELSE 0 END;";

            return await ExistsAsync(SQL, new { ExternalId = externalId, ExcludeUserId = excludeUserId }, cancellationToken);
        }

        public async Task<int?> GetEffectiveRankAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            const string SQL = @"
                SELECT MIN(r.Rank)
                FROM [rbac].[UserRole] ur
                INNER JOIN [rbac].[Role] r ON r.Id = ur.RoleId
                WHERE ur.UserId = @UserId;";

            CommandDefinition command = new(SQL, new { UserId = userId }, cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<int?>(command);
        }

        public async Task<ActorScope> GetActorScopeByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(externalId))
            {
                return new ActorScope();
            }

            using IDbConnection connection = _context.CreateConnection();

            // TOP (1) ordered by Rank, rather than MIN(Rank), so IsSystem comes from that same role row.
            const string SQL = @"
                SELECT TOP (1) r.Rank, r.IsSystem AS IsSystemRole
                FROM [rbac].[UserRole] ur
                INNER JOIN [rbac].[User] u ON u.Id = ur.UserId
                INNER JOIN [rbac].[Role] r ON r.Id = ur.RoleId
                WHERE u.ExternalId = @ExternalId AND u.IsActive = 1
                ORDER BY r.Rank;";

            CommandDefinition command = new(SQL, new { ExternalId = externalId }, cancellationToken: cancellationToken);

            return await connection.QueryFirstOrDefaultAsync<ActorScope>(command) ?? new ActorScope();
        }

        public async Task<IReadOnlyList<RoleRank>> GetRanksForRoleIdsAsync(IReadOnlyCollection<int> roleIds, CancellationToken cancellationToken = default)
        {
            if (roleIds is null || roleIds.Count == 0)
            {
                return [];
            }

            using IDbConnection connection = _context.CreateConnection();

            const string SQL = @"
                SELECT r.Id AS RoleId, r.Rank
                FROM [rbac].[Role] r
                WHERE r.Id IN @RoleIds;";

            CommandDefinition command = new(SQL, new { RoleIds = roleIds }, cancellationToken: cancellationToken);

            IEnumerable<RoleRank> ranks = await connection.QueryAsync<RoleRank>(command);

            return [.. ranks];
        }

        public async Task<int> CountActiveUsersInRoleAsync(int roleId, Guid? excludeUserId, CancellationToken cancellationToken = default)
        {
            using IDbConnection connection = _context.CreateConnection();

            const string SQL = @"
                SELECT COUNT(1)
                FROM [rbac].[UserRole] ur
                INNER JOIN [rbac].[User] u ON u.Id = ur.UserId
                WHERE ur.RoleId = @RoleId
                  AND u.IsActive = 1
                  AND (@ExcludeUserId IS NULL OR u.Id <> @ExcludeUserId);";

            CommandDefinition command = new(SQL, new { RoleId = roleId, ExcludeUserId = excludeUserId }, cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<int>(command);
        }

        private async Task<bool> ExistsAsync(string sql, object parameters, CancellationToken cancellationToken)
        {
            using IDbConnection connection = _context.CreateConnection();

            CommandDefinition command = new(sql, parameters, cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<bool>(command);
        }

        private static object BuildListParameters(UserQueryFilter filter)
        {
            int page = filter.Page < 1 ? 1 : filter.Page;
            int pageSize = filter.PageSize < 1 ? UserQueryFilter.DEFAULT_PAGE_SIZE : filter.PageSize;

            return new
            {
                Search = string.IsNullOrWhiteSpace(filter.Search) ? null : $"%{filter.Search.Trim()}%",
                IncludeInactive = filter.IncludeInactive,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Row shape of the listing query, before the aggregated role names are split.
        /// </summary>
        private sealed class UserListRow
        {
            public Guid Id { get; set; }

            public string Email { get; set; }

            public string DisplayName { get; set; }

            public bool IsActive { get; set; }

            public string RoleNames { get; set; }
        }
    }
}
