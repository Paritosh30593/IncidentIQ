using System;
using System.Threading.Tasks;
using IC.Application.ServiceContracts.Common;
using IC.Application.ServiceContracts.Permission;
using Microsoft.AspNetCore.Authorization;

namespace IC.WebAPI.Authorization
{
    /// <summary>
    /// Succeeds only when the caller's effective permission set contains the required key. Leaving the
    /// requirement unhandled yields 403 for an authenticated caller, and 401 for an anonymous one.
    /// </summary>
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionService _permissionService;
        private readonly ICurrentUserService _currentUserService;

        public PermissionAuthorizationHandler(IPermissionService permissionService, ICurrentUserService currentUserService)
        {
            _permissionService = permissionService
                ?? throw new ArgumentNullException(nameof(permissionService));
            _currentUserService = currentUserService
                ?? throw new ArgumentNullException(nameof(currentUserService));
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            string externalId = _currentUserService.ExternalId;

            if (string.IsNullOrWhiteSpace(externalId))
            {
                return;
            }

            if (await _permissionService.HasPermissionAsync(externalId, requirement.PermissionKey))
            {
                context.Succeed(requirement);
            }
        }
    }
}
