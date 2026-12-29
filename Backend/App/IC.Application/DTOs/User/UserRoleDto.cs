using System;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a role assigned to a user, including its unique identifier, name, rank, and the timestamp when it was assigned.
    /// </summary>
    public class UserRoleDto
    {
        /// <summary>
        /// The unique identifier of the role.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// The name of the role.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The rank or priority of the role.
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// The timestamp when the role was assigned to the user.
        /// </summary>
        public DateTime AssignedAt { get; set; }
    }
}
