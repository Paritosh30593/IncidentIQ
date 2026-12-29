using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using IC.Application.RepositoryContracts.Query;
using IC.Application.ServiceContracts.Common;
using Microsoft.AspNetCore.Http;

namespace IC.WebAPI.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        /// <summary>
        /// Entra ID object identifier. The long form is what inbound claim mapping produces; the short form is
        /// what a token carries when mapping is disabled.
        /// </summary>
        private const string OBJECT_ID_CLAIM_TYPE = "http://schemas.microsoft.com/identity/claims/objectidentifier";
        private const string OBJECT_ID_SHORT_CLAIM_TYPE = "oid";

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserQueries _userQueries;

        private Guid? _userId;
        private bool _isResolved;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor, IUserQueries userQueries)
        {
            _httpContextAccessor = httpContextAccessor
                ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _userQueries = userQueries
                ?? throw new ArgumentNullException(nameof(userQueries));
        }

        public string ExternalId
        {
            get
            {
                ClaimsPrincipal principal = _httpContextAccessor.HttpContext?.User;

                return principal?.FindFirstValue(OBJECT_ID_CLAIM_TYPE)
                    ?? principal?.FindFirstValue(OBJECT_ID_SHORT_CLAIM_TYPE);
            }
        }

        public Guid? UserId => _userId;

        public async Task<Guid?> ResolveUserIdAsync(CancellationToken cancellationToken = default)
        {
            if (_isResolved)
            {
                return _userId;
            }

            string externalId = ExternalId;

            _userId = string.IsNullOrWhiteSpace(externalId)
                ? null
                : await _userQueries.GetIdByExternalIdAsync(externalId, cancellationToken);

            _isResolved = true;

            return _userId;
        }
    }
}
