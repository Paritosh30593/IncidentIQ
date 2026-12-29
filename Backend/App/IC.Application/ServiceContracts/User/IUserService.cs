using System;
using System.Threading;
using System.Threading.Tasks;
using IC.Application.DTOs.Common;
using IC.Application.DTOs.User;

namespace IC.Application.ServiceContracts.User
{
    /// <summary>
    /// User administration. Holding the matching <c>user:*</c> permission is enforced by the endpoint policy;
    /// every method here additionally enforces the rank boundary from the RBAC spec, so a Manager reaching an
    /// Admin — or granting a role above its own tier — fails even with the key.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Reads a single user with their roles.
        /// </summary>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">No user with that id exists.</exception>
        Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reads one page of users. Soft-deleted users are excluded unless the filter asks for them.
        /// </summary>
        Task<PagedResult<UserListItemDto>> GetAllAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a user and assigns their roles. With no roles given, the user gets <c>Viewer</c>.
        /// </summary>
        /// <exception cref="Exceptions.ConflictException">The email or external id is already taken.</exception>
        /// <exception cref="Exceptions.ForbiddenException">A requested role is above the caller's tier.</exception>
        Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a user's details, and their roles when <c>RoleIds</c> is supplied.
        /// </summary>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">No user with that id exists.</exception>
        /// <exception cref="Exceptions.ConflictException">The email is already taken by another user.</exception>
        /// <exception cref="Exceptions.ForbiddenException">The target or a requested role is above the caller's tier, the change would remove the last active SuperAdmin, or the caller is demoting themselves.</exception>
        Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a user by clearing <c>IsActive</c>. Their role assignments and temporal history are kept,
        /// so reactivation restores them. Already-inactive users are a no-op.
        /// </summary>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">No user with that id exists.</exception>
        /// <exception cref="Exceptions.ForbiddenException">The target is above the caller's tier, the target is the last active SuperAdmin, or the caller is deleting themselves.</exception>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Replaces a user's role set with exactly the roles given.
        /// </summary>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">No user with that id exists.</exception>
        /// <exception cref="Exceptions.ForbiddenException">The target or a requested role is above the caller's tier, the change would remove the last active SuperAdmin, or the caller is demoting themselves.</exception>
        Task<UserDto> AssignRolesAsync(Guid id, AssignRolesRequest request, CancellationToken cancellationToken = default);
    }
}
