using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WenTime.Application.DTOS;
using WenTime.Application.WeChatLogin;

namespace WenTime.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("wechat-login")]
        [AllowAnonymous]
        public async Task<IActionResult> WeChatLogin([FromBody] WeChatLoginBean request)
        {
            var command = new WeChatLoginCommand(request.Code,request.UserName, request.AvatarUrl);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("check")]
        [Authorize] // 需要认证
        public IActionResult Check()
        {
            return Ok(new { valid = true });
        }

        [HttpPost("refresh-token")]
        [Authorize] // 需要认证
        public async Task<IActionResult> RenewToken(RefreshTokenCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);
        }
    }
}
