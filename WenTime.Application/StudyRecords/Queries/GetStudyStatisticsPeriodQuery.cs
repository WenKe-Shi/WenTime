using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// 统计数据周期类型
    /// </summary>
    public enum StatisticsPeriodType
    {
        Weekly,
        Monthly,
        Yearly
    }
    
    /// <summary>
    /// 获取学习统计周期数据的查询
    /// </summary>
    public class GetStudyStatisticsPeriodQuery : IRequest<StudyStatisticsPeriodBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 周期类型
        /// </summary>
        public StatisticsPeriodType PeriodType { get; set; }
        
        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }
        
        /// <summary>
        /// 月份（仅当PeriodType为Monthly时有效）
        /// </summary>
        public int? Month { get; set; }
        
        /// <summary>
        /// 周数（仅当PeriodType为Weekly时有效）
        /// </summary>
        public int? Week { get; set; }
        
        /// <summary>
        /// 指定日期（可用于自动推导年份、月份或周数）
        /// </summary>
        public DateTime? Date { get; set; }
    }
    
    /// <summary>
    /// 处理GetStudyStatisticsPeriodQuery的处理程序
    /// </summary>
    public class GetStudyStatisticsPeriodQueryHandler : IRequestHandler<GetStudyStatisticsPeriodQuery, StudyStatisticsPeriodBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUserRepository _userRepository;
        
        public GetStudyStatisticsPeriodQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IUserRepository userRepository)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _userRepository = userRepository;
        }
        
        public async Task<StudyStatisticsPeriodBean> Handle(GetStudyStatisticsPeriodQuery request, CancellationToken cancellationToken)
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
            
            // 计算开始和结束日期
            DateTime startDate, endDate;
            CalculateDateRange(request, out startDate, out endDate);
            
            // 获取指定期间的学习记录
            var records = await _studyRecordRepository.GetRecordsByDateRangeAsync(request.UserId, startDate, endDate);
            var recordsList = records.ToList();
            
            // 获取科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s.Name);
            
            // 计算科目分布
            var subjectDistribution = CalculateSubjectDistribution(recordsList, subjectDict);
            
            // 计算趋势数据
            var trendData = CalculateTrendData(recordsList, request.PeriodType, startDate, endDate);
            
            // 创建并返回结果
            return new StudyStatisticsPeriodBean
            {
                SubjectDistribution = subjectDistribution,
                TrendData = trendData
            };
        }
        
        // 计算日期范围
        private void CalculateDateRange(GetStudyStatisticsPeriodQuery request, out DateTime startDate, out DateTime endDate)
        {
            var currentDate = request.Date ?? DateTime.Today;
            
            switch (request.PeriodType)
            {
                case StatisticsPeriodType.Weekly:
                    // 使用当前日期获取年份和周数
                    var calendar = CultureInfo.CurrentCulture.Calendar;
                    
                    // 如果没有指定周数，使用当前日期的周数
                    if (!request.Week.HasValue)
                    {
                        int currentWeekNumber = calendar.GetWeekOfYear(currentDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                        request.Week = currentWeekNumber;
                    }
                    
                    // 计算周的开始和结束日期
                    int year = request.Year;
                    int weekNumber = request.Week.Value;
                    
                    // 计算该年第一天
                    DateTime jan1 = new DateTime(year, 1, 1);
                    
                    // 计算该年第一周的星期一
                    int daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
                    if (daysOffset > 0) daysOffset -= 7;
                    DateTime firstMonday = jan1.AddDays(daysOffset);
                    
                    // 计算指定周的开始日期
                    startDate = firstMonday.AddDays((weekNumber - 1) * 7);
                    endDate = startDate.AddDays(6);
                    break;
                    
                case StatisticsPeriodType.Monthly:
                    // 如果指定了日期但没有指定月份和年份，则自动推导
                    if (request.Date.HasValue && !request.Month.HasValue)
                    {
                        request.Year = currentDate.Year;
                        request.Month = currentDate.Month;
                    }
                    
                    // 计算月的开始和结束日期
                    int month = request.Month ?? 1;
                    startDate = new DateTime(request.Year, month, 1);
                    endDate = startDate.AddMonths(1).AddDays(-1);
                    break;
                    
                case StatisticsPeriodType.Yearly:
                    // 如果指定了日期但没有指定年份，则自动推导
                    if (request.Date.HasValue)
                    {
                        request.Year = currentDate.Year;
                    }
                    
                    // 计算年的开始和结束日期
                    startDate = new DateTime(request.Year, 1, 1);
                    endDate = new DateTime(request.Year, 12, 31);
                    break;
                    
                default:
                    throw new ArgumentOutOfRangeException(nameof(request.PeriodType), "不支持的统计周期类型");
            }
        }
        
        // 计算科目分布
        private List<SubjectDistributionBean> CalculateSubjectDistribution(List<WenTime.Core.Models.StudyRecord> records, Dictionary<int, string> subjectDict)
        {
            // 按科目分组汇总学习分钟数
            var subjectMinutes = records
                .GroupBy(r => r.SubjectId)
                .Select(g => new
                {
                    SubjectId = g.Key,
                    Minutes = g.Sum(r => r.StudyMinutes)
                })
                .ToList();
            
            // 计算总分钟数
            int totalMinutes = subjectMinutes.Sum(s => s.Minutes);
            
            // 转换为DTO
            var result = new List<SubjectDistributionBean>();
            foreach (var subject in subjectMinutes)
            {
                string subjectName = "未知科目";
                if (subjectDict.TryGetValue(subject.SubjectId, out string name))
                {
                    subjectName = name;
                }
                
                int percentage = totalMinutes > 0 
                    ? (int)Math.Round((double)subject.Minutes / totalMinutes * 100) 
                    : 0;
                
                result.Add(new SubjectDistributionBean
                {
                    SubjectName = subjectName,
                    Minutes = subject.Minutes,
                    Percentage = percentage
                });
            }
            
            // 按学习分钟数降序排序
            return result.OrderByDescending(s => s.Minutes).ToList();
        }
        
        // 计算趋势数据
        private List<TrendDataBean> CalculateTrendData(List<WenTime.Core.Models.StudyRecord> records, StatisticsPeriodType periodType, DateTime startDate, DateTime endDate)
        {
            // 创建结果集合
            var result = new List<TrendDataBean>();
            
            // 按日期分组汇总学习分钟数
            var dailyMinutes = records
                .Where(r => r.StudyDate.HasValue)
                .GroupBy(r => r.StudyDate.Value.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => r.StudyMinutes)
                );
            
            switch (periodType)
            {
                case StatisticsPeriodType.Weekly:
                    // 为一周内的每一天创建趋势数据
                    for (int i = 0; i < 7; i++)
                    {
                        var date = startDate.AddDays(i);
                        int minutes = dailyMinutes.ContainsKey(date.Date) ? dailyMinutes[date.Date] : 0;
                        
                        result.Add(new TrendDataBean
                        {
                            DayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(date.DayOfWeek),
                            Day = date.Day,
                            Minutes = minutes,
                            Date = date
                        });
                    }
                    break;
                    
                case StatisticsPeriodType.Monthly:
                    // 为这个月的每一天创建趋势数据
                    int daysInMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
                    for (int day = 1; day <= daysInMonth; day++)
                    {
                        var date = new DateTime(startDate.Year, startDate.Month, day);
                        int minutes = dailyMinutes.ContainsKey(date.Date) ? dailyMinutes[date.Date] : 0;
                        
                        result.Add(new TrendDataBean
                        {
                            Day = day,
                            Minutes = minutes,
                            Date = date
                        });
                    }
                    break;
                    
                case StatisticsPeriodType.Yearly:
                    // 为这一年的每个月创建趋势数据
                    for (int month = 1; month <= 12; month++)
                    {
                        var monthlyMinutes = 0;
                        var date = new DateTime(startDate.Year, month, 1);
                        var lastDayOfMonth = date.AddMonths(1).AddDays(-1);
                        
                        // 汇总这个月的分钟数
                        for (var day = date; day <= lastDayOfMonth; day = day.AddDays(1))
                        {
                            if (dailyMinutes.ContainsKey(day.Date))
                            {
                                monthlyMinutes += dailyMinutes[day.Date];
                            }
                        }
                        
                        result.Add(new TrendDataBean
                        {
                            Month = month,
                            Minutes = monthlyMinutes,
                            Date = date
                        });
                    }
                    break;
            }
            
            return result;
        }
    }
} 