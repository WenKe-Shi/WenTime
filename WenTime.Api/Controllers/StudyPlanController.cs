using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyPlans.Commands;
using WenTime.Application.StudyPlans.Queries;
using WenTime.Core.Exceptions;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyPlanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudyPlanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("daily")]
        public async Task<ActionResult<List<StudyPlanBean>>> GetDailyStudyPlan(int userId, int? subjectId = null, [FromQuery] DateTime? date = null)
        {
            var plans = await _mediator.Send(new GetDailyStudyPlanQuery 
            { 
                UserId = userId,
                SubjectId = subjectId,
                Date = date
            });
            return Ok(plans);
        }

        [HttpGet("weekly")]
        public async Task<ActionResult<WeeklyStudyPlanBean>> GetWeeklyStudyPlan(int userId, int? subjectId = null, [FromQuery] DateTime? date = null)
        {
            var plan = await _mediator.Send(new GetWeeklyStudyPlanQuery 
            { 
                UserId = userId,
                SubjectId = subjectId,
                Date = date 
            });
            return Ok(plan);
        }
        
        [HttpPost]
        public async Task<ActionResult<StudyPlanBean>> CreateStudyPlan(CreateStudyPlanCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        
        [HttpPut]
        public async Task<ActionResult<StudyPlanBean>> UpdateStudyPlan(UpdateStudyPlanCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        
        /// <summary>
        /// 删除学习计划
        /// </summary>
        /// <param name="id">学习计划ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteStudyPlan(int id, [FromQuery] int userId)
        {
            try
            {
                var result = await _mediator.Send(new DeleteStudyPlanCommand 
                { 
                    Id = id, 
                    UserId = userId 
                });
                
                return Ok(new { success = true, message = "学习计划删除成功" });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ForbiddenException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (BusinessLogicException ex)
            {
                return BadRequest(new { success = false, message = ex.Message, errorCode = ex.ErrorCode });
            }
            catch (Exception ex)
            {
                // 全局中间件将处理此异常
                throw;
            }
        }
        
        [HttpGet("default")]
        public async Task<ActionResult<List<StudyPlanBean>>> GetDefaultPlans(int userId)
        {
            var plans = await _mediator.Send(new GetDefaultPlansQuery { UserId = userId });
            return Ok(plans);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<StudyPlanBean>>> GetAllActivePlansByUserId(int userId)
        {
            var plans = await _mediator.Send(new GetStudyPlanByUserIdQuery(userId));
            return Ok(plans);
        }
    }
} 