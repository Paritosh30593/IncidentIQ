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
    public class UpdateUserApiRequest
    {
        [FromRoute(Name = "id")]
        public Guid Id { get; set; }

        [FromBody]
        public UpdateUserRequest Body { get; set; }
    }

    [Authorize(Policy = Permission.User.Update)]
    [Route("api/users")]
    public class Update
    : EndpointBaseAsync
        .WithRequest<UpdateUserApiRequest>
        .WithActionResult<UserDto>
    {
        private readonly IUserService _userService;

        public Update(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Updates a user's details, and their roles when RoleIds is supplied.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public override async Task<ActionResult<UserDto>> HandleAsync(UpdateUserApiRequest request, CancellationToken cancellationToken = default)
        {
            UserDto result = await _userService.UpdateAsync(request.Id, request.Body, cancellationToken);

            return Ok(result);
        }
    }
}
