using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UserEntity = IC.Domain.Entities.User;

namespace IC.Application.RepositoryContracts.Command
{
    public interface IUserCommands
    {
        /// <summary>
        /// Loads a tracked user together with their role assignments, ready to mutate.
        /// </summary>
        /// <returns>The tracked user, or <c>null</c> when no such row exists.</returns>
        Task<UserEntity> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages a new user for insertion.
        /// </summary>
        Task AddAsync(UserEntity user, CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages the user's role set to become exactly <paramref name="roleIds"/>: assignments not in the list
        /// are removed, missing ones are added. Assignments that survive keep their original
        /// <c>AssignedBy</c>/<c>AssignedAt</c> so the audit trail is not rewritten.
        /// </summary>
        /// <param name="assignedBy">Internal id of the acting user, recorded on newly added assignments.</param>
        void ReplaceRoles(UserEntity user, IReadOnlyCollection<int> roleIds, Guid? assignedBy);

        /// <summary>
        /// Persists every staged change in one transaction.
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
