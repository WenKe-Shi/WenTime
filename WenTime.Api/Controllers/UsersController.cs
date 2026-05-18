using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WenTime.Application.Users.Commands;
using WenTime.Application.Users.Queries;
using WenTime.Core.Models;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateUser(CreateCommand command)
        {
            var userId = await _mediator.Send(command);
            return Ok(userId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var product = await _mediator.Send(new GetByIdQuery(id));
            return Ok(product);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var product = await _mediator.Send(new GetAllQuery());
            return Ok(product);
        }



        [HttpPut]
        public async Task<ActionResult<User>> Update(UpdateUserCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }
    }
}
