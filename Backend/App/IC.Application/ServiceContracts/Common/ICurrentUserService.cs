using System;
using System.Threading;
using System.Threading.Tasks;

namespace IC.Application.ServiceContracts.Common
{
    /// <summary>
    /// Resolves the identity of the user making the current request, for audit and authorization purposes.
    /// </summary>
    public interface ICurrentUserService
    {
        /// <summary>
        /// The current user's Entra ID <c>oid</c> claim, or <c>null</c> when unauthenticated. This is the
        /// identifier permission resolution keys off, since it maps to <c>User.ExternalId</c>.
        /// </summary>
        string ExternalId { get; }

        /// <summary>
        /// The internal <see cref="IC.Domain.Entities.User"/> id of the current user, or <c>null</c> when
        /// unresolved (unauthenticated, background contexts, or an <c>oid</c> with no matching row).
        /// Populated by <see cref="ResolveUserIdAsync"/> once per request, so audit writes can read it
        /// synchronously.
        /// </summary>
        Guid? UserId { get; }

        /// <summary>
        /// Looks up and caches the internal user id for <see cref="ExternalId"/>. Call once per request before
        /// anything reads <see cref="UserId"/>; repeat calls return the cached value.
        /// </summary>
        Task<Guid?> ResolveUserIdAsync(CancellationToken cancellationToken = default);
    }
}
