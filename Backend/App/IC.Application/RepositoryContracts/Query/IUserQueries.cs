using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IC.Application.DTOs.User;

namespace IC.Application.RepositoryContracts.Query
{
    public interface IUserQueries
    {
        /// <summary>
        /// Reads a single user with their roles.
        /// </summary>
        /// <param name="id">The internal user id.</param>
        /// <returns>The user, or <c>null</c> when no such row exists.</returns>
        Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reads one page of users, ordered by display name, with each user's role names flattened.
        /// </summary>
        Task<IReadOnlyList<UserListItemDto>> GetPagedAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);

        /// <summary>
        /// Counts the users matching <paramref name="filter"/>, ignoring its paging fields.
        /// </summary>
        Task<int> CountAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);

        /// <summary>
        /// Resolves the internal user id for an Entra ID <c>oid</c>.
        /// </summary>
        /// <returns>The user id, or <c>null</c> when the <c>oid</c> matches no row.</returns>
        Task<Guid?> GetIdByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Whether any user already holds <paramref name="email"/>.
        /// </summary>
        /// <param name="excludeUserId">User to ignore, so a user does not conflict with themselves on update.</param>
        Task<bool> EmailExistsAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Whether any user already holds <paramref name="externalId"/>.
        /// </summary>
        /// <param name="excludeUserId">User to ignore, so a user does not conflict with themselves on update.</param>
        Task<bool> ExternalIdExistsAsync(string externalId, Guid? excludeUserId, CancellationToken cancellationToken = default);

        /// <summary>
        /// The target user's privilege tier: the lowest <c>Role.Rank</c> across their roles.
        /// </summary>
        /// <returns>The rank, or <c>null</c> when the user holds no roles (treated as the weakest tier).</returns>
        Task<int?> GetEffectiveRankAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// The acting user's privilege boundary, resolved from their Entra ID <c>oid</c>. Inactive and unknown
        /// users resolve to an empty scope, which can act on nothing.
        /// </summary>
        Task<ActorScope> GetActorScopeByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Ranks of the given roles. Roles that do not exist are simply absent from the result, which lets the
        /// caller validate existence and rank from one round trip.
        /// </summary>
        Task<IReadOnlyList<RoleRank>> GetRanksForRoleIdsAsync(IReadOnlyCollection<int> roleIds, CancellationToken cancellationToken = default);

        /// <summary>
        /// Counts active users holding a role, used to prevent locking the system out of its last SuperAdmin.
        /// </summary>
        /// <param name="excludeUserId">User to ignore, i.e. "how many would remain if this one changed".</param>
        Task<int> CountActiveUsersInRoleAsync(int roleId, Guid? excludeUserId, CancellationToken cancellationToken = default);
    }
}
