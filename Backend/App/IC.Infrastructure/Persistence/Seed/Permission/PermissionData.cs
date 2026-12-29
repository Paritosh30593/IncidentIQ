using PermissionEntity = IC.Domain.Entities.Permission;

namespace IC.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Aggregates the permission rows each feature declares in its own <c>PermissionData.{Feature}.cs</c> file.
    /// Ids are unique across all features, not per feature.
    /// </summary>
    public static partial class PermissionData
    {
        public static readonly PermissionEntity[] Permissions =
        [
            .. User.All
        ];
    }
}
