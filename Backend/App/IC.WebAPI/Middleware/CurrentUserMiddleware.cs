using System;
using System.Threading.Tasks;
using IC.Application.ServiceContracts.Common;
using Microsoft.AspNetCore.Http;

namespace IC.WebAPI.Middleware
{
    /// <summary>
    /// Resolves the authenticated caller's internal user id once per request, so audit writes can read
    /// <see cref="ICurrentUserService.UserId"/> synchronously instead of blocking on a lookup inside
    /// <c>SaveChanges</c>.
    /// </summary>
    public class CurrentUserMiddleware
    {
        private readonly RequestDelegate _next;

        public CurrentUserMiddleware(RequestDelegate next)
        {
            _next = next
                ?? throw new ArgumentNullException(nameof(next));
        }

        public async Task InvokeAsync(HttpContext context, ICurrentUserService currentUserService)
        {
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                await currentUserService.ResolveUserIdAsync(context.RequestAborted);
            }

            await _next(context);
        }
    }
}
