using System.Collections.Generic;
using System.Linq;
using IC.Domain.Entities;

namespace IC.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Aggregates the role grants each feature declares in its own <c>RolePermissionData.{Feature}.cs</c> file.
    /// </summary>
    public static partial class RolePermissionData
    {
        public static readonly RolePermission[] RolePermissions =
        [
            .. User.All
        ];

        /// <summary>
        /// Grants every listed permission to every listed role. A feature whose roles need different
        /// permissions combines several calls.
        /// </summary>
        private static IEnumerable<RolePermission> Grant(int[] roleIds, int[] permissionIds) =>
            roleIds.SelectMany(roleId => permissionIds.Select(permissionId => new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId
            }));
    }
}
