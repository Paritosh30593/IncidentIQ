using System;
using System.Collections.Generic;
using IC.Domain.Common;

namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents a user within the system, including their identity, status, and audit information.
    /// </summary>
    public class User : BaseEntity<Guid>, IHasCreatedAt, IHasUpdatedAt
    {
        /// <summary>
        /// The external identifier for the user, typically provided by an identity provider.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// The email address of the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The display name of the user.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Indicates whether the user is currently active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// The timestamp when the user was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The ID of the user who created this user record.
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// The user entity who created this user record.
        /// </summary>
        public User CreatedByUser { get; set; }

        /// <summary>
        /// The timestamp when the user was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The ID of the user who last updated this user record.
        /// </summary>
        public Guid? UpdatedBy { get; set; }

        /// <summary>
        /// The user entity who last updated this user record.
        /// </summary>
        public User UpdatedByUser { get; set; }

        /// <summary>
        /// The collection of user-role associations for this user.
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = [];
    }
}
