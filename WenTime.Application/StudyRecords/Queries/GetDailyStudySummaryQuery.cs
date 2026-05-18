using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;
using WenTime.Core.Exceptions;
using WenTime.Core.Enums;

namespace WenTime.Application.StudyRecords.Queries
{
    /// <summary>
    /// 获取用户当日打卡总结的查询
    /// </summary>
    public class GetDailyStudySummaryQuery : IRequest<DailyStudySummaryBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 日期（可选，默认为当天）
        /// </summary>
        public DateTime? Date { get; set; }
    }
    
    /// <summary>
    /// 处理GetDailyStudySummaryQuery的处理程序
    /// </summary>
    public class GetDailyStudySummaryQueryHandler : IRequestHandler<GetDailyStudySummaryQuery, DailyStudySummaryBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IUserRepository _userRepository;

        public GetDailyStudySummaryQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            IStudyPlanRepository studyPlanRepository,
            ISubjectRepository subjectRepository,
            IUserRepository userRepository)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _studyPlanRepository = studyPlanRepository;
            _userRepository = userRepository;
        }
        
        public async Task<DailyStudySummaryBean> Handle(GetDailyStudySummaryQuery request, CancellationToken cancellationToken)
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
            
            // 如果没有指定日期，使用当前日期
            var targetDate = request.Date ?? DateTime.Today;
            
            // 获取当天的学习记录
            var todayRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.UserId, targetDate.Date, targetDate.Date);
            var recordsList = todayRecords.ToList();

            // 获取当天的学习计划
            var todayPlans = await _studyPlanRepository.GetTodayPlansForAllSubjectsAsync(request.UserId, targetDate);

            // 计算打卡次数
            int checkinCount = recordsList.Count;

            // 计算总目标分钟数和总完成分钟数
            int totalGoalMinutes = todayPlans.Sum(p => p.DailyGoalMinutes);
            int totalCompletedMinutes = recordsList.Sum(r => r.StudyMinutes);

            // 获取打卡总天数
            int totalStudyDays = await _studyRecordRepository.GetTotalStudyDaysAsync(request.UserId);
            
            // 获取连续打卡天数
            int streakDays = await _studyRecordRepository.GetCurrentStreakDaysAsync(request.UserId, targetDate);

            // 判断今天是否已打卡
            bool hasCheckedInToday = recordsList.Any();
            
            // 获取所有科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);

            // 按科目计算完成情况
            var subjectCompletedMinutes = recordsList
                .GroupBy(r => r.SubjectId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => r.StudyMinutes)
                );

            // 创建各科目学习进度
            var subjectProgress = new List<SubjectProgressBean>();
            foreach (var plan in todayPlans)
            {
                var progress = new SubjectProgressBean
                {
                    SubjectId = plan.SubjectId,
                    SubjectName = plan.Subject?.Name ?? $"未知科目({plan.SubjectId})",
                    GoalMinutes = plan.DailyGoalMinutes,
                    CompletedMinutes = 0,
                    Percentage = 0
                };

                // 如果有完成记录，计算百分比
                if (subjectCompletedMinutes.TryGetValue(plan.SubjectId, out int minutes))
                {
                    progress.CompletedMinutes = minutes;
                    progress.Percentage = (int)Math.Min(100, Math.Round((double)minutes / plan.DailyGoalMinutes * 100));
                }

                subjectProgress.Add(progress);
            }
            
            // 计算总体完成进度百分比 - 使用各科目进度的加权平均值
            int completionPercentage = 0;
            if (subjectProgress.Count > 0 && subjectProgress.Sum(p => p.GoalMinutes) > 0)
            {
                // 加权平均：每个科目的权重为其目标分钟数占总目标分钟数的比例
                double weightedSum = subjectProgress.Sum(p => p.Percentage * ((double)p.GoalMinutes / totalGoalMinutes));
                completionPercentage = (int)Math.Round(weightedSum);
            }

            // 创建并返回结果
            return new DailyStudySummaryBean
            {
                Date = targetDate,
                TodayTotalGoalMinutes = totalGoalMinutes,
                TodayTotalCompletedMinutes = totalCompletedMinutes,
                TotalStudyDays = totalStudyDays,
                StreakDays = streakDays,
                HasCheckedInToday = hasCheckedInToday,
                CheckinCount = checkinCount,
                CompletionPercentage = completionPercentage,
                SubjectProgress = subjectProgress
            };
        }
    }
} 