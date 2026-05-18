using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Exceptions;
using WenTime.Core.Models;
using WenTime.Core.Enums;

namespace WenTime.Application.StudyRecords.Queries
{
    /// <summary>
    /// 获取月度打卡日历数据的查询
    /// </summary>
    public class GetMonthlyStudyCalendarQuery : IRequest<MonthlyStudyCalendarBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }
        
        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }
    }
    
    /// <summary>
    /// 处理GetMonthlyStudyCalendarQuery的处理程序
    /// </summary>
    public class GetMonthlyStudyCalendarQueryHandler : IRequestHandler<GetMonthlyStudyCalendarQuery, MonthlyStudyCalendarBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly IUserRepository _userRepository;
        
        public GetMonthlyStudyCalendarQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            IUserRepository userRepository)
        {
            _studyRecordRepository = studyRecordRepository;
            _userRepository = userRepository;
        }
        
        public async Task<MonthlyStudyCalendarBean> Handle(GetMonthlyStudyCalendarQuery request, CancellationToken cancellationToken)
        {
            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法访问");
            }
            
            // 计算月份的开始和结束日期
            var startDate = new DateTime(request.Year, request.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            
            // 获取这个月的所有打卡记录
            var monthlyRecords = await _studyRecordRepository.GetMonthlyRecordsAsync(
                request.UserId, request.Year, request.Month);
            var recordsList = monthlyRecords.ToList();
            
            // 创建结果对象
            var result = new MonthlyStudyCalendarBean
            {
                Year = request.Year,
                Month = request.Month,
                Days = new List<DailyStudyStatus>()
            };
            
            // 按日期分组统计
            var dailyStats = recordsList
                .Where(r => r.StudyDate.HasValue)
                .GroupBy(r => r.StudyDate.Value.Date)
                .ToDictionary(
                    g => g.Key,
                    g => new { 
                        HasCheckedIn = true,
                        TotalMinutes = g.Sum(r => r.StudyMinutes)
                    }
                );
            
            // 添加每一天的记录
            int daysInMonth = DateTime.DaysInMonth(request.Year, request.Month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(request.Year, request.Month, day);
                
                if (dailyStats.TryGetValue(date, out var stats))
                {
                    result.Days.Add(new DailyStudyStatus
                    {
                        Date = date,
                        HasCheckedIn = stats.HasCheckedIn,
                        TotalMinutes = stats.TotalMinutes
                    });
                }
                else
                {
                    result.Days.Add(new DailyStudyStatus
                    {
                        Date = date,
                        HasCheckedIn = false,
                        TotalMinutes = 0
                    });
                }
            }
            
            return result;
        }
    }
} 