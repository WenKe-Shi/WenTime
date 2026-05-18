using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WenTime.Application.DTOS;
using WenTime.Application.Subjects.Commands;
using WenTime.Application.Subjects.Queries;
using WenTime.Application.Users.Queries;
using WenTime.Core.Models;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubjectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<SubjectBean>>> GetAllSubjects()
        //{
        //    var subjects = await _mediator.Send(new GetAllSubjectsQuery());
        //    return Ok(subjects);
        //}

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<SubjectBean>>> GetSubjectsByUserId(int userId)
        {
            var subjects = await _mediator.Send(new GetSubjectsByUserIdQuery(userId));
            return Ok(subjects);
        }

        [HttpGet("active/user/{userId}")]
        public async Task<ActionResult<IEnumerable<SubjectBean>>> GetAllSubjectsByUserIdAndPlan(int userId)
        {
            var subjects = await _mediator.Send(new GetSubjectsByUserIdAndPlanQuery(userId));
            return Ok(subjects);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateSubject(CreateSubjectCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        /// <summary>
        /// 删除科目
        /// </summary>
        /// <param name="id">科目ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteSubject(int id, [FromQuery] int userId)
        {
            var result = await _mediator.Send(new DeleteSubjectCommand 
            { 
                Id = id, 
                UserId = userId 
            });
            
            return Ok(result);
        }

        /// <summary>
        /// 更新科目
        /// </summary>
        /// <returns>操作结果</returns>
        [HttpPut]
        public async Task<ActionResult<SubjectBean>> UpdateSubject(UpdateSubjectCommand command)
        {
            var subject = await _mediator.Send(command);
            return Ok(subject);
        }
    }
}
