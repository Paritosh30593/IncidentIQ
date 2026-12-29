using System;

namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents the association between a user and a role.
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// The ID of the associated user.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// The associated user entity.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// The ID of the associated role.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// The associated role entity.
        /// </summary>
        public Role Role { get; set; }

        /// <summary>
        /// The ID of the user who assigned this role.
        /// </summary>
        public Guid? AssignedBy { get; set; }

        /// <summary>
        /// The user entity who assigned this role.
        /// </summary>
        public User AssignedByUser { get; set; }

        /// <summary>
        /// The timestamp when the role was assigned to the user.
        /// </summary>
        public DateTime AssignedAt { get; set; }
    }
}
