using System.Collections.Generic;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a request to update an existing user's details, including their email, display name, active status, and roles.
    /// </summary>
    public class UpdateUserRequest
    {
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
        /// The user's complete role set after the update. Null leaves the existing roles untouched; an empty
        /// list clears them.
        /// </summary>
        public IReadOnlyList<int> RoleIds { get; set; }
    }
}
