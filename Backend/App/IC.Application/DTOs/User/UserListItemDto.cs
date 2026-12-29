using System;
using System.Collections.Generic;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a simplified view of a user for listing purposes, including their unique identifier, email, display name, active status, and assigned role names.
    /// </summary>
    public class UserListItemDto
    {
        /// <summary>
        /// The unique identifier of the user.
        /// </summary>
        public Guid Id { get; set; }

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
        /// The names of the roles assigned to the user.
        /// </summary>
        public IReadOnlyList<string> Roles { get; set; } = [];
    }
}
