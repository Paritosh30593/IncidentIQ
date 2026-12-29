using System.Collections.Generic;

namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents a request to assign roles to a user, specifying the complete set of roles the user should have after the assignment.
    /// </summary>
    public class AssignRolesRequest
    {
        /// <summary>
        /// The complete set of role IDs that the user should have after the assignment. Roles not included in this list will be removed from the user.
        /// </summary>
        public IReadOnlyList<int> RoleIds { get; set; }
    }
}
