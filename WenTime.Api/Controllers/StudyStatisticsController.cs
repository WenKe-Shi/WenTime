using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.Interfaces;
using WenTime.Application.StudyRecords.Queries;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyStatisticsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudyStatisticsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 获取周统计数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="year">年份（可选，默认使用date参数的年份或当前年份）</param>
        /// <param name="week">周数（可选，默认使用date参数的周数或当前周数）</param>
        /// <param name="date">日期（可选，用于自动确定年份和周数，默认为当前日期）</param>
        /// <returns>周统计数据，包含科目分布和每日趋势</returns>
        [HttpGet("weekly")]
        public async Task<ActionResult<StudyStatisticsPeriodBean>> GetWeeklyStatistics(
            int userId, 
            int? year = null,
            int? week = null,
            [FromQuery] DateTime? date = null)
        {
            var currentDate = date ?? DateTime.Today;
            
            var query = new GetStudyStatisticsPeriodQuery
            {
                UserId = userId,
                PeriodType = StatisticsPeriodType.Weekly,
                Year = year ?? currentDate.Year,
                Week = week,
                Date = date
            };
            
            var statistics = await _mediator.Send(query);
            return Ok(statistics);
        }

        /// <summary>
        /// 获取月统计数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="year">年份（可选，默认使用date参数的年份或当前年份）</param>
        /// <param name="month">月份（可选，默认使用date参数的月份或当前月份）</param>
        /// <param name="date">日期（可选，用于自动确定年份和月份，默认为当前日期）</param>
        /// <returns>月统计数据，包含科目分布和每日趋势</returns>
        [HttpGet("monthly")]
        public async Task<ActionResult<StudyStatisticsPeriodBean>> GetMonthlyStatistics(
            int userId,
            int? year = null,
            int? month = null,
            [FromQuery] DateTime? date = null)
        {
            var currentDate = date ?? DateTime.Today;
            
            var query = new GetStudyStatisticsPeriodQuery
            {
                UserId = userId,
                PeriodType = StatisticsPeriodType.Monthly,
                Year = year ?? currentDate.Year,
                Month = month ?? currentDate.Month,
                Date = date
            };
            
            var statistics = await _mediator.Send(query);
            return Ok(statistics);
        }

        /// <summary>
        /// 获取年统计数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="year">年份（可选，默认为当前年份）</param>
        /// <returns>年统计数据，包含科目分布和月度趋势</returns>
        [HttpGet("yearly")]
        public async Task<ActionResult<StudyStatisticsPeriodBean>> GetYearlyStatistics(
            int userId,
            int? year = null)
        {
            var currentYear = year ?? DateTime.Today.Year;
            
            var query = new GetStudyStatisticsPeriodQuery
            {
                UserId = userId,
                PeriodType = StatisticsPeriodType.Yearly,
                Year = currentYear
            };
            
            var statistics = await _mediator.Send(query);
            return Ok(statistics);
        }
        
        /// <summary>
        /// 获取今日学习总结
        /// </summary>
        [HttpGet("today")]
        public async Task<ActionResult<DailyStudySummaryBean>> GetTodaySummary(int userId, [FromQuery] DateTime? date = null)
        {
            var summary = await _mediator.Send(new GetDailyStudySummaryQuery { UserId = userId, Date = date });
            return Ok(summary);
        }

        /// <summary>
        /// 获取用户总体学习统计
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>用户总体学习统计数据，包含总学习时间、连续天数、总天数、徽章等信息</returns>
        [HttpGet("total")]
        public async Task<ActionResult<UserTotalStudyStatisticsBean>> GetTotalStatistics(int userId)
        {
            var statistics = await _mediator.Send(new GetUserTotalStudyStatisticsQuery
            {
                UserId = userId
            });
            return Ok(statistics);
        }

        /// <summary>
        /// 获取用户总体学习统计
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>用户总体学习统计数据，包含总学习时间、连续天数、总天数、徽章等信息</returns>
        [HttpGet("tomato")]
        public async Task<ActionResult<TomotaStatisticsBean>> GetTomatoTotalStatistics(int userId, [FromQuery] DateTime? date)
        {
            var searchDate = date ?? DateTime.Today;
            var todayStatics = await _mediator.Send(new SearchStudyRecordsQuery {UserId = userId, IsTomatoClock = true, StartDate = searchDate, EndDate = searchDate });
            var totalStatics = await _mediator.Send(new SearchStudyRecordsQuery {UserId = userId, IsTomatoClock = true });
            var todayTomatoStreaks = todayStatics.Records.Count();
            var todayTomatoMinutes = todayStatics.Records.Sum(t => t.StudyMinutes);
            var totalTomatoStreaks = totalStatics.Records.Count();
            var totalTomatoMinutes = totalStatics.Records.Sum(t => t.StudyMinutes);
            var statistics = new TomotaStatisticsBean {
                TodayTomatoStreakCount = todayTomatoStreaks,
                TodayTomatoStreakMinutes = todayTomatoMinutes,
                TotalTomatoStreakCount = totalTomatoStreaks,
                TotalTomatoStreakMinutes = totalTomatoMinutes,
            };

            return Ok(statistics);
        }

        [HttpGet("export")]
        public async Task<ActionResult> ExportStudyRecords(int userId, DateTime startDate, DateTime endDate, [FromQuery] string format = "json")
        {
            try
            {
                var query = new ExportStudyRecordsQuery
                {
                    UserId = userId,
                    StartDate = startDate,
                    EndDate = endDate,
                    ExportFormat = format.ToLower()
                };
                
                var data = await _mediator.Send(query);
                
                switch (format.ToLower())
                {
                    case "csv":
                        var exportService = HttpContext.RequestServices.GetRequiredService<WenTime.Application.Interfaces.IExportService>();
                        var csvBytes = await exportService.ExportToCsvAsync(data);
                        return File(csvBytes, "text/csv", $"study_records_{userId}_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
                    
                    case "json":
                    default:
                        return Ok(data);
                }
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
} 