using System.Collections.Generic;
using IC.Domain.Common;

namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents a permission within the system, associated with a specific feature and roles.
    /// </summary>
    public class Permission : BaseEntity<int>
    {
        /// <summary>
        /// The unique key identifying the permission.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// The description of the permission.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The ID of the feature this permission is associated with.
        /// </summary>
        public int FeatureId { get; set; }

        /// <summary>
        /// The feature entity this permission is associated with.
        /// </summary>
        public Feature Feature { get; set; }

        /// <summary>
        /// The collection of role-permission associations for this permission.
        /// </summary>
        public ICollection<RolePermission> RolePermissions { get; set; } = [];
    }
}
