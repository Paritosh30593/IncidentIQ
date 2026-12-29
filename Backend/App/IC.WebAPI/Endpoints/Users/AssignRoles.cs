using System;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.ApiEndpoints;
using IC.Application.DTOs.User;
using IC.Application.ServiceContracts.User;
using IC.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IC.WebAPI.Endpoints.Users
{
    /// <summary>
    /// Binds the route id and the request body into the single request object Ardalis endpoints take.
    /// </summary>
    public class AssignRolesApiRequest
    {
        [FromRoute(Name = "id")]
        public Guid Id { get; set; }

        [FromBody]
        public AssignRolesRequest Body { get; set; }
    }

    [Authorize(Policy = Permission.User.ManageRoles)]
    [Route("api/users")]
    public class AssignRoles
    : EndpointBaseAsync
        .WithRequest<AssignRolesApiRequest>
        .WithActionResult<UserDto>
    {
        private readonly IUserService _userService;

        public AssignRoles(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Replaces a user's role set with exactly the roles given.
        /// </summary>
        [HttpPut("{id:guid}/roles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public override async Task<ActionResult<UserDto>> HandleAsync(AssignRolesApiRequest request, CancellationToken cancellationToken = default)
        {
            UserDto result = await _userService.AssignRolesAsync(request.Id, request.Body, cancellationToken);

            return Ok(result);
        }
    }
}
