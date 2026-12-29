using PermissionEntity = IC.Domain.Entities.Permission;
using PermissionKeys = IC.Domain.Constants.Permission;

namespace IC.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Seed data for user-related permissions.
    /// </summary>
    public static partial class PermissionData
    {
        public static class User
        {
            public const int ViewId = 1;
            public const int CreateId = 2;
            public const int UpdateId = 3;
            public const int DeleteId = 4;
            public const int ManageRolesId = 5;

            public static readonly PermissionEntity[] All =
            [
                new PermissionEntity
                {
                    Id = ViewId,
                    Key = PermissionKeys.User.View,
                    Description = "View user accounts and their role assignments.",
                    FeatureId = FeatureData.UserFeatureId
                },
                new PermissionEntity
                {
                    Id = CreateId,
                    Key = PermissionKeys.User.Create,
                    Description = "Create user accounts.",
                    FeatureId = FeatureData.UserFeatureId
                },
                new PermissionEntity
                {
                    Id = UpdateId,
                    Key = PermissionKeys.User.Update,
                    Description = "Update user accounts.",
                    FeatureId = FeatureData.UserFeatureId
                },
                new PermissionEntity
                {
                    Id = DeleteId,
                    Key = PermissionKeys.User.Delete,
                    Description = "Deactivate (soft-delete) user accounts.",
                    FeatureId = FeatureData.UserFeatureId
                },
                new PermissionEntity
                {
                    Id = ManageRolesId,
                    Key = PermissionKeys.User.ManageRoles,
                    Description = "Assign and remove a user's roles.",
                    FeatureId = FeatureData.UserFeatureId
                }
            ];
        }
    }
}
