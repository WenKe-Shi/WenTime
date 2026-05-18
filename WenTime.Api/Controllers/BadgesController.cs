using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Application.Badges.Commands;
using WenTime.Application.Badges.Queries;
using WenTime.Application.DTOS;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BadgesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BadgesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<BadgeBean>> CreateBadge(CreateBadgeCommand command)
        {
            var badge = await _mediator.Send(command);
            return Ok(badge);
        }

        [HttpGet]
        public async Task<ActionResult<List<BadgeBean>>> GetAllBadges()
        {
            var badges = await _mediator.Send(new GetAllBadgesQuery());
            return Ok(badges);
        }
    }
} 