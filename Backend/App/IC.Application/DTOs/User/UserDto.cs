using System;
using System.Collections.Generic;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a user, including their unique identifier, external ID, email, display name, active status, creation and update timestamps, and assigned roles.
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// The unique identifier of the user.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The user's external ID (e.g., Entra ID <c>oid</c>).
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// The user's email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The user's display name.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Indicates whether the user is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// The timestamp when the user was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The timestamp when the user was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The roles assigned to the user.
        /// </summary>
        public IReadOnlyList<UserRoleDto> Roles { get; set; } = [];
    }
}
