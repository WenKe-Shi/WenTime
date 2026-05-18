using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyRecords.Commands;
using WenTime.Application.StudyRecords.Queries;
using WenTime.Core.Exceptions;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyRecordsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudyRecordsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 搜索打卡记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="subjectId">科目ID（可选）</param>
        /// <param name="isTomatoClock">是否番茄钟打卡（可选）</param>
        /// <param name="isMakeupRecord">是否补打卡（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <param name="keyword">内容关键词（可选）</param>
        /// <param name="pageSize">每页记录数（默认20）</param>
        /// <param name="pageIndex">页码（默认1）</param>
        /// <returns>符合条件的打卡记录</returns>
        [HttpGet("search")]
        public async Task<ActionResult<StudyRecordSearchResultBean>> SearchRecords(
            int userId, 
            [FromQuery] int? subjectId = null,
            [FromQuery] bool? isTomatoClock = null,
            [FromQuery] bool? isMakeupRecord = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string keyword = null,
            [FromQuery] int pageSize = 20,
            [FromQuery] int pageIndex = 1)
        {
            var result = await _mediator.Send(new SearchStudyRecordsQuery
            {
                UserId = userId,
                SubjectId = subjectId,
                IsTomatoClock = isTomatoClock,
                IsMakeupRecord = isMakeupRecord,
                StartDate = startDate,
                EndDate = endDate,
                Keyword = keyword,
                PageSize = pageSize,
                PageIndex = pageIndex
            });
            
            return Ok(result);
        }
        
        // 可能已存在的其他API
        [HttpGet("{id}")]
        public async Task<ActionResult<StudyRecordBean>> GetById(int id)
        {
            var record = await _mediator.Send(new GetStudyRecordByIdQuery(id));
            return Ok(record);
        }
        
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<StudyRecordBean>>> GetByUserId(int userId)
        {
            var records = await _mediator.Send(new GetStudyRecordsByUserIdQuery(userId));
            return Ok(records);
        }
        
        [HttpPost]
        public async Task<ActionResult<long>> Create(StudyRecordBean studyRecord)
        {
            try
            {
                var id = await _mediator.Send(new CreateStudyRecordCommand(studyRecord));
                return Ok(id);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (BusinessLogicException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "创建学习记录失败" });
            }
        }
        
        /// <summary>
        /// 创建补打卡记录
        /// </summary>
        /// <param name="studyRecord">补打卡记录信息</param>
        /// <returns>创建的记录ID</returns>
        [HttpPost("makeup")]
        public async Task<ActionResult<long>> CreateMakeupRecord(StudyRecordBean studyRecord)
        {
            try
            {
                // 确保设置为补打卡记录
                studyRecord.IsMakeupRecord = true;
                
                var id = await _mediator.Send(new CreateStudyRecordCommand(studyRecord));
                return Ok(id);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (BusinessLogicException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "创建补打卡记录失败" });
            }
        }

        /// <summary>
        /// 删除学习记录
        /// </summary>
        /// <param name="id">学习记录ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> Delete(int id, [FromQuery] int userId)
        {
            try
            {
                var result = await _mediator.Send(new DeleteStudyRecordCommand 
                { 
                    Id = id, 
                    UserId = userId 
                });
                
                return Ok(new { success = true, message = "学习记录删除成功" });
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

        /// <summary>
        /// 获取月度打卡日历数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="year">年份</param>
        /// <param name="month">月份</param>
        /// <returns>月度打卡日历数据</returns>
        [HttpGet("monthly")]
        public async Task<ActionResult<MonthlyStudyCalendarBean>> GetMonthlyCalendar(int userId, int year, int month)
        {
            var calendar = await _mediator.Send(new GetMonthlyStudyCalendarQuery
            {
                UserId = userId,
                Year = year,
                Month = month
            });

            return Ok(calendar);
        }

        /// <summary>
        /// 获取某一天的详细打卡记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="date">日期</param>
        /// <returns>当天的详细打卡记录</returns>
        [HttpGet("daily")]
        public async Task<ActionResult<DailyStudyRecordsBean>> GetDailyRecords(int userId, [FromQuery] DateTime date)
        {
            var records = await _mediator.Send(new GetDailyStudyRecordsQuery
            {
                UserId = userId,
                Date = date
            });

            return Ok(records);
        }
    }
} 