using System;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.ApiEndpoints;
using IC.Application.DTOs.Common;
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
    public class GetAll
    : EndpointBaseAsync
        .WithRequest<UserQueryFilter>
        .WithActionResult<PagedResult<UserListItemDto>>
    {
        private readonly IUserService _userService;

        public GetAll(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Lists users, newest paging metadata included. Soft-deleted users are excluded unless asked for.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public override async Task<ActionResult<PagedResult<UserListItemDto>>> HandleAsync([FromQuery] UserQueryFilter request, CancellationToken cancellationToken = default)
        {
            PagedResult<UserListItemDto> result = await _userService.GetAllAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
