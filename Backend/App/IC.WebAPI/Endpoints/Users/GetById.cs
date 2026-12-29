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
    [Authorize(Policy = Permission.User.View)]
    [Route("api/users")]
    public class GetById
    : EndpointBaseAsync
        .WithRequest<Guid>
        .WithActionResult<UserDto>
    {
        private readonly IUserService _userService;

        public GetById(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Gets a single user with their role assignments.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public override async Task<ActionResult<UserDto>> HandleAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            UserDto result = await _userService.GetByIdAsync(id, cancellationToken);

            return Ok(result);
        }
    }
}
