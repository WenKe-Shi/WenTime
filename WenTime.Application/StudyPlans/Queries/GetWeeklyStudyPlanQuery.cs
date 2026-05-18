using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyPlans.Queries
{
    public class GetWeeklyStudyPlanQuery : IRequest<WeeklyStudyPlanBean>
    {
        public int UserId { get; set; }
        public int? SubjectId { get; set; } // 可选参数，指定科目
        public DateTime? Date { get; set; } // 可选参数，指定日期
    }

    public class GetWeeklyStudyPlanQueryHandler : IRequestHandler<GetWeeklyStudyPlanQuery, WeeklyStudyPlanBean>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;

        public GetWeeklyStudyPlanQueryHandler(
            IStudyPlanRepository studyPlanRepository, 
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IMapper mapper)
        {
            _studyPlanRepository = studyPlanRepository;
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _mapper = mapper;
        }

        public async Task<WeeklyStudyPlanBean> Handle(GetWeeklyStudyPlanQuery request, CancellationToken cancellationToken)
        {
            // 更新过期计划的活跃状态
            await _studyPlanRepository.UpdatePlansActiveStatusAsync();
            
            // 如果没有指定日期，使用当前日期
            var targetDate = request.Date ?? DateTime.Today;

            // 计算本周的开始和结束日期（星期一到星期日）
            var culture = CultureInfo.CurrentCulture;
            var diff = targetDate.DayOfWeek - culture.DateTimeFormat.FirstDayOfWeek;
            if (diff < 0)
                diff += 7;

            var weekStart = targetDate.AddDays(-diff).Date;
            var weekEnd = weekStart.AddDays(6).Date;

            // 获取本周的学习计划
            List<StudyPlan> plans;

            if (request.SubjectId.HasValue)
            {
                // 如果指定了科目，获取该科目的计划
                plans = await _studyPlanRepository.GetWeeklyPlanBySubjectAsync(
                    request.UserId, request.SubjectId.Value, weekStart, weekEnd);
            }
            else
            {
                // 否则获取所有科目的计划
                plans = await _studyPlanRepository.GetWeeklyPlanAsync(request.UserId, weekStart, weekEnd);
            }
            
            // 获取科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);
            
            // 获取本周的学习记录，用于计算完成情况
            var weekRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.UserId, weekStart, weekEnd);
            var recordsList = weekRecords.ToList();
            
            // 获取今天的日期，用于区分过去和未来的日期
            var today = DateTime.Today;
            
            // 每日学习记录 - 按日期分组
            var dailyCompletedMinutes = recordsList
                .GroupBy(r => r.StudyDate.Value.Date)
                .ToDictionary(
                    g => g.Key.ToString("yyyy-MM-dd"),
                    g => g.Sum(r => r.StudyMinutes)
                );
            
            // 按日期和科目分组的学习记录
            var dailySubjectMinutes = recordsList
                .GroupBy(r => new { Date = r.StudyDate.Value.Date, r.SubjectId })
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => r.StudyMinutes)
                );

            // 计算总计划分钟数
            int totalPlannedMinutes = 0;
            
            // 计算每天需要打卡的总时间
            var dailyTotalPlannedMinutes = new Dictionary<string, int>();
            
            // 初始化本周每一天的计划分钟数
            for (int i = 0; i < 7; i++)
            {
                var day = weekStart.AddDays(i);
                dailyTotalPlannedMinutes[day.ToString("yyyy-MM-dd")] = 0;
            }
            
            // 遍历每个计划，计算它们在本周内的分钟数
            foreach (var plan in plans)
            {
                // 计算此计划在本周内有效的日期范围
                var planStart = plan.StartDate > weekStart ? plan.StartDate : weekStart;
                var planEnd = plan.EndDate < weekEnd ? plan.EndDate : weekEnd;
                
                // 遍历计划有效的每一天
                for (var day = planStart; day <= planEnd; day = day.AddDays(1))
                {
                    var dateKey = day.ToString("yyyy-MM-dd");
                    dailyTotalPlannedMinutes[dateKey] += plan.DailyGoalMinutes;
                    totalPlannedMinutes += plan.DailyGoalMinutes;
                }
            }
            
            // 计算本周已完成的总分钟数
            int totalCompletedMinutes = recordsList.Sum(r => r.StudyMinutes);
            
            // 映射计划到DTO并填充附加信息
            var dailyPlans = _mapper.Map<List<StudyPlanBean>>(plans);
            foreach (var planBean in dailyPlans)
            {
                // 设置科目名称
                if (subjectDict.ContainsKey(planBean.SubjectId))
                {
                    planBean.SubjectName = subjectDict[planBean.SubjectId].Name;
                }
                
                // 计算今天的完成情况
                var key = new { Date = today, SubjectId = planBean.SubjectId };
                if (dailySubjectMinutes.TryGetValue(key, out int completedMinutes))
                {
                    planBean.CompletedMinutes = completedMinutes;
                    planBean.ProgressPercentage = (int)Math.Min(100, Math.Round((double)completedMinutes / planBean.DailyGoalMinutes * 100));
                    planBean.IsCompleted = completedMinutes >= planBean.DailyGoalMinutes;
                }
                else
                {
                    planBean.CompletedMinutes = 0;
                    planBean.ProgressPercentage = 0;
                    planBean.IsCompleted = false;
                }
            }

            var weeklyPlan = new WeeklyStudyPlanBean
            {
                WeekStart = weekStart,
                WeekEnd = weekEnd,
                DailyPlans = dailyPlans,
                TotalPlannedMinutes = totalPlannedMinutes,
                TotalCompletedMinutes = totalCompletedMinutes,
                DailyTotalPlannedMinutes = dailyTotalPlannedMinutes,
                DailyTotalCompletedMinutes = dailyCompletedMinutes
            };

            return weeklyPlan;
        }
    }
} 