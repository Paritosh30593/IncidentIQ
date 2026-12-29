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
    [Authorize(Policy = Permission.User.Create)]
    [Route("api/users")]
    public class Create
    : EndpointBaseAsync
        .WithRequest<CreateUserRequest>
        .WithActionResult<UserDto>
    {
        private readonly IUserService _userService;

        public Create(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Creates a user. With no roles supplied the user is assigned Viewer.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public override async Task<ActionResult<UserDto>> HandleAsync([FromBody] CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            UserDto result = await _userService.CreateAsync(request, cancellationToken);

            return Created($"/api/users/{result.Id}", result);
        }
    }
}
