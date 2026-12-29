using System;
using System.Collections.Generic;
using IC.Domain.Common;

namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents a role within the system, defining its name, description, privilege rank, and associated permissions and users.
    /// </summary>
    public class Role : BaseEntity<int>, IHasCreatedAt
    {
        /// <summary>
        /// The name of the role, typically unique within the system.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// A brief description of the role's purpose and responsibilities.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Indicates whether the role is a system-defined role with special privileges.
        /// </summary>
        public bool IsSystem { get; set; }

        /// <summary>
        /// Privilege tier, where the lowest number is the highest privilege. Drives the assignment-scope rule in the RBAC spec:
        /// an actor may act on roles ranked below their own, and on their own tier only when their role is
        /// <see cref="IsSystem"/>.
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// The timestamp when the role was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The collection of user-role associations for this role.
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = [];

        /// <summary>
        /// The collection of role-permission associations for this role.
        /// </summary>
        public ICollection<RolePermission> RolePermissions { get; set; } = [];
    }
}
