using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IC.Application.DTOs.Common;
using IC.Application.DTOs.User;
using IC.Application.Exceptions;
using IC.Application.RepositoryContracts.Command;
using IC.Application.RepositoryContracts.Query;
using IC.Application.ServiceContracts.Common;
using IC.Application.ServiceContracts.Permission;
using IC.Application.ServiceContracts.User;
using IC.Domain.Constants;
using Microsoft.Extensions.Logging;
using UserEntity = IC.Domain.Entities.User;

namespace IC.Application.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUserQueries _userQueries;
        private readonly IUserCommands _userCommands;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserQueries userQueries,
            IUserCommands userCommands,
            ICurrentUserService currentUserService,
            IPermissionService permissionService,
            ILogger<UserService> logger)
        {
            _userQueries = userQueries
                ?? throw new ArgumentNullException(nameof(userQueries));
            _userCommands = userCommands
                ?? throw new ArgumentNullException(nameof(userCommands));
            _currentUserService = currentUserService
                ?? throw new ArgumentNullException(nameof(currentUserService));
            _permissionService = permissionService
                ?? throw new ArgumentNullException(nameof(permissionService));
            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            UserDto user = await _userQueries.GetByIdAsync(id, cancellationToken);

            return user ?? throw new KeyNotFoundException($"User {id} was not found.");
        }

        public async Task<PagedResult<UserListItemDto>> GetAllAsync(UserQueryFilter filter, CancellationToken cancellationToken = default)
        {
            UserQueryFilter effectiveFilter = Normalize(filter);

            IReadOnlyList<UserListItemDto> items = await _userQueries.GetPagedAsync(effectiveFilter, cancellationToken);
            int totalCount = await _userQueries.CountAsync(effectiveFilter, cancellationToken);

            return new PagedResult<UserListItemDto>
            {
                Items = items,
                Page = effectiveFilter.Page,
                PageSize = effectiveFilter.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            RequireText(request.ExternalId, nameof(request.ExternalId));
            RequireText(request.Email, nameof(request.Email));
            RequireText(request.DisplayName, nameof(request.DisplayName));

            ActorScope actor = await GetActorScopeAsync(cancellationToken);

            IReadOnlyList<int> roleIds = request.RoleIds is null || request.RoleIds.Count == 0
                ? [SystemRole.DefaultRoleId]
                : [.. request.RoleIds.Distinct()];

            await EnsureRolesAssignableAsync(actor, roleIds, cancellationToken);

            if (await _userQueries.ExternalIdExistsAsync(request.ExternalId, null, cancellationToken))
            {
                throw new ConflictException($"A user with external id '{request.ExternalId}' already exists.");
            }

            if (await _userQueries.EmailExistsAsync(request.Email, null, cancellationToken))
            {
                throw new ConflictException($"A user with email '{request.Email}' already exists.");
            }

            Guid? actorUserId = _currentUserService.UserId;

            UserEntity user = new()
            {
                Id = Guid.NewGuid(),
                ExternalId = request.ExternalId.Trim(),
                Email = request.Email.Trim(),
                DisplayName = request.DisplayName.Trim(),
                IsActive = true
            };

            await _userCommands.AddAsync(user, cancellationToken);
            _userCommands.ReplaceRoles(user, roleIds, actorUserId);
            await _userCommands.SaveChangesAsync(cancellationToken);

            _permissionService.InvalidateUser(user.ExternalId);

            _logger.LogInformation(
                "User {ActorUserId} created user {TargetUserId} with roles {RoleIds}",
                actorUserId,
                user.Id,
                roleIds);

            return await _userQueries.GetByIdAsync(user.Id, cancellationToken);
        }

        public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            RequireText(request.Email, nameof(request.Email));
            RequireText(request.DisplayName, nameof(request.DisplayName));

            UserEntity user = await _userCommands.GetForUpdateAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} was not found.");

            ActorScope actor = await GetActorScopeAsync(cancellationToken);
            await EnsureTargetInScopeAsync(actor, id, cancellationToken);

            Guid? actorUserId = _currentUserService.UserId;
            bool isSelf = actorUserId == id;

            if (isSelf && !request.IsActive)
            {
                throw new ForbiddenException("You cannot deactivate your own account.");
            }

            IReadOnlyList<int> roleIds = request.RoleIds is null ? null : [.. request.RoleIds.Distinct()];

            if (roleIds is not null)
            {
                IReadOnlyList<RoleRank> ranks = await EnsureRolesAssignableAsync(actor, roleIds, cancellationToken);
                EnsureNotSelfDemotion(actor, isSelf, ranks);
            }

            await EnsureSuperAdminRemainsAsync(user, roleIds, request.IsActive, cancellationToken);

            if (!string.Equals(user.Email, request.Email.Trim(), StringComparison.OrdinalIgnoreCase)
                && await _userQueries.EmailExistsAsync(request.Email, id, cancellationToken))
            {
                throw new ConflictException($"A user with email '{request.Email}' already exists.");
            }

            user.Email = request.Email.Trim();
            user.DisplayName = request.DisplayName.Trim();
            user.IsActive = request.IsActive;

            if (roleIds is not null)
            {
                _userCommands.ReplaceRoles(user, roleIds, actorUserId);
            }

            await _userCommands.SaveChangesAsync(cancellationToken);

            _permissionService.InvalidateUser(user.ExternalId);

            _logger.LogInformation(
                "User {ActorUserId} updated user {TargetUserId} (active {IsActive}, roles {RoleIds})",
                actorUserId,
                id,
                request.IsActive,
                roleIds);

            return await _userQueries.GetByIdAsync(id, cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            UserEntity user = await _userCommands.GetForUpdateAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} was not found.");

            ActorScope actor = await GetActorScopeAsync(cancellationToken);
            await EnsureTargetInScopeAsync(actor, id, cancellationToken);

            Guid? actorUserId = _currentUserService.UserId;

            if (actorUserId == id)
            {
                throw new ForbiddenException("You cannot delete your own account.");
            }

            if (!user.IsActive)
            {
                return;
            }

            await EnsureSuperAdminRemainsAsync(user, null, false, cancellationToken);

            user.IsActive = false;

            await _userCommands.SaveChangesAsync(cancellationToken);

            _permissionService.InvalidateUser(user.ExternalId);

            _logger.LogInformation("User {ActorUserId} deactivated user {TargetUserId}", actorUserId, id);
        }

        public async Task<UserDto> AssignRolesAsync(Guid id, AssignRolesRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            UserEntity user = await _userCommands.GetForUpdateAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} was not found.");

            ActorScope actor = await GetActorScopeAsync(cancellationToken);
            await EnsureTargetInScopeAsync(actor, id, cancellationToken);

            Guid? actorUserId = _currentUserService.UserId;
            bool isSelf = actorUserId == id;

            IReadOnlyList<int> roleIds = request.RoleIds is null ? [] : [.. request.RoleIds.Distinct()];

            IReadOnlyList<RoleRank> ranks = await EnsureRolesAssignableAsync(actor, roleIds, cancellationToken);
            EnsureNotSelfDemotion(actor, isSelf, ranks);

            await EnsureSuperAdminRemainsAsync(user, roleIds, user.IsActive, cancellationToken);

            _userCommands.ReplaceRoles(user, roleIds, actorUserId);

            await _userCommands.SaveChangesAsync(cancellationToken);

            _permissionService.InvalidateUser(user.ExternalId);

            _logger.LogInformation(
                "User {ActorUserId} set roles {RoleIds} on user {TargetUserId}",
                actorUserId,
                roleIds,
                id);

            return await _userQueries.GetByIdAsync(id, cancellationToken);
        }

        /// <summary>
        /// The one boundary test shared by the assignment guard and the target guard, so the two cannot drift:
        /// an actor reaches strictly below their own tier, plus their own tier when their role is a system role
        /// (which is how Admin manages a peer Admin but Manager cannot manage a peer Manager).
        /// </summary>
        private static bool CanActOn(ActorScope actor, int? targetRank)
        {
            if (actor.Rank is null)
            {
                return false;
            }

            if (targetRank is null)
            {
                return true;
            }

            return targetRank > actor.Rank
                || (targetRank == actor.Rank && actor.IsSystemRole);
        }

        private Task<ActorScope> GetActorScopeAsync(CancellationToken cancellationToken)
        {
            return _userQueries.GetActorScopeByExternalIdAsync(_currentUserService.ExternalId, cancellationToken);
        }

        private async Task<IReadOnlyList<RoleRank>> EnsureRolesAssignableAsync(ActorScope actor, IReadOnlyCollection<int> roleIds, CancellationToken cancellationToken)
        {
            IReadOnlyList<RoleRank> ranks = await _userQueries.GetRanksForRoleIdsAsync(roleIds, cancellationToken);

            if (ranks.Count != roleIds.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(roleIds), "One or more of the requested roles do not exist.");
            }

            RoleRank outOfScope = ranks.FirstOrDefault(rank => !CanActOn(actor, rank.Rank));

            if (outOfScope is not null)
            {
                throw new ForbiddenException($"You cannot assign role {outOfScope.RoleId}, which ranks at or above your own.");
            }

            return ranks;
        }

        private async Task EnsureTargetInScopeAsync(ActorScope actor, Guid targetUserId, CancellationToken cancellationToken)
        {
            int? targetRank = await _userQueries.GetEffectiveRankAsync(targetUserId, cancellationToken);

            if (!CanActOn(actor, targetRank))
            {
                throw new ForbiddenException($"You cannot administer user {targetUserId}, who ranks at or above you.");
            }
        }

        /// <summary>
        /// Blocks an actor from stripping their own privilege, which would otherwise lock them out mid-request.
        /// </summary>
        private static void EnsureNotSelfDemotion(ActorScope actor, bool isSelf, IReadOnlyList<RoleRank> newRanks)
        {
            if (!isSelf || actor.Rank is null)
            {
                return;
            }

            int? newRank = newRanks.Count == 0 ? null : newRanks.Min(rank => rank.Rank);

            if (newRank is null || newRank > actor.Rank)
            {
                throw new ForbiddenException("You cannot lower your own privilege level.");
            }
        }

        /// <summary>
        /// Must run before the user's roles are mutated — it reads the assignments still on the entity.
        /// </summary>
        private async Task EnsureSuperAdminRemainsAsync(UserEntity user, IReadOnlyCollection<int> newRoleIds, bool willBeActive, CancellationToken cancellationToken)
        {
            bool holdsSuperAdmin = user.UserRoles.Any(x => x.RoleId == SystemRole.SuperAdminId);

            if (!holdsSuperAdmin)
            {
                return;
            }

            bool keepsSuperAdmin = willBeActive
                && (newRoleIds is null || newRoleIds.Contains(SystemRole.SuperAdminId));

            if (keepsSuperAdmin)
            {
                return;
            }

            int remaining = await _userQueries.CountActiveUsersInRoleAsync(SystemRole.SuperAdminId, user.Id, cancellationToken);

            if (remaining == 0)
            {
                throw new ForbiddenException("This change would leave no active SuperAdmin, locking the system out of role and feature management.");
            }
        }

        private static UserQueryFilter Normalize(UserQueryFilter filter)
        {
            UserQueryFilter source = filter ?? new UserQueryFilter();

            return new UserQueryFilter
            {
                Page = source.Page < 1 ? 1 : source.Page,
                PageSize = source.PageSize < 1
                    ? UserQueryFilter.DEFAULT_PAGE_SIZE
                    : Math.Min(source.PageSize, UserQueryFilter.MAX_PAGE_SIZE),
                Search = source.Search,
                IncludeInactive = source.IncludeInactive
            };
        }

        private static void RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(parameterName);
            }
        }
    }
}
