using System;
using Microsoft.AspNetCore.Authorization;

namespace IC.WebAPI.Authorization
{
    /// <summary>
    /// Requires the caller to hold a single permission key, resolved from the database rather than the token.
    /// </summary>
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public PermissionRequirement(string permissionKey)
        {
            if (string.IsNullOrWhiteSpace(permissionKey))
            {
                throw new ArgumentNullException(nameof(permissionKey));
            }

            PermissionKey = permissionKey;
        }

        public string PermissionKey { get; }
    }
}
