using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.UserBadges.Commands;
using WenTime.Application.UserBadges.Queries;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserBadgesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserBadgesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<UserBadgeBean>>> GetUserBadges(int userId)
        {
            var userBadges = await _mediator.Send(new GetUserBadgesQuery { UserID = userId });
            return Ok(userBadges);
        }

        [HttpPost("update-progress")]
        public async Task<ActionResult<UserBadgeBean>> UpdateUserBadgeProgress(UpdateUserBadgeProgressCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
} 