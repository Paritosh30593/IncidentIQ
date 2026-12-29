using System.Collections.Generic;

namespace IC.Domain.Constants
{
    public static partial class Permission
    {
        public static class User
        {
            /// <summary>
            /// Name of the feature that groups these keys for UI/admin display.
            /// </summary>
            public const string Feature = nameof(Entities.User);

            public const string View = "user:view";
            public const string Create = "user:create";
            public const string Update = "user:update";
            public const string Delete = "user:delete";
            public const string ManageRoles = "user:manage-roles";

            public static readonly IReadOnlyList<string> All =
            [
                View,
                Create,
                Update,
                Delete,
                ManageRoles
            ];
        }
    }
}
