using System.Collections.Generic;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a request to create a new user, including their external ID, email, display name, and roles to assign.
    /// </summary>
    public class CreateUserRequest
    {
        /// <summary>
        /// The user's Entra ID <c>oid</c>.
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
        /// Roles to assign. Empty or null assigns <c>Viewer</c> (least privilege).
        /// </summary>
        public IReadOnlyList<int> RoleIds { get; set; }
    }
}
