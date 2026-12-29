namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents the association between a role and a permission within the system.
    /// Each instance links a specific role to a specific permission.
    /// </summary>
    public class RolePermission
    {
        /// <summary>
        /// The ID of the associated role.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// The associated role entity.
        /// </summary>
        public Role Role { get; set; }

        /// <summary>
        /// The ID of the associated permission.
        /// </summary>
        public int PermissionId { get; set; }

        /// <summary>
        /// The associated permission entity.
        /// </summary>
        public Permission Permission { get; set; }
    }
}
