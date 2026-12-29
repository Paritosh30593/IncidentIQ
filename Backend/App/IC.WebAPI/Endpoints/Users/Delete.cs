using System;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.ApiEndpoints;
using IC.Application.ServiceContracts.User;
using IC.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IC.WebAPI.Endpoints.Users
{
    [Authorize(Policy = Permission.User.Delete)]
    [Route("api/users")]
    public class Delete
    : EndpointBaseAsync
        .WithRequest<Guid>
        .WithActionResult
    {
        private readonly IUserService _userService;

        public Delete(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Soft-deletes a user by clearing IsActive. Role assignments and history are preserved.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public override async Task<ActionResult> HandleAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            await _userService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
