using IC.Domain.Constants;
using IC.Domain.Entities;

namespace IC.Infrastructure.Persistence.Seed
{
    public static partial class RolePermissionData
    {
        public static class User
        {
            /// <summary>
            /// Grants for the <c>user:*</c> keys. Agent and Viewer are deliberately absent — that absence is
            /// what makes the Users page inaccessible to them. Manager holds the keys but its reach is narrowed at
            /// runtime by the rank boundary (see the RBAC spec, "Role hierarchy and assignment scope").
            /// </summary>
            public static readonly RolePermission[] All =
            [
                .. Grant(
                    [
                        SystemRole.SuperAdminId,
                        SystemRole.AdminId,
                        SystemRole.ManagerId
                    ],
                    [
                        PermissionData.User.ViewId,
                        PermissionData.User.CreateId,
                        PermissionData.User.UpdateId,
                        PermissionData.User.DeleteId,
                        PermissionData.User.ManageRolesId
                    ])
            ];
        }
    }
}
