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

namespace WenTime.Application.StudyPlans.Queries
{
    public class GetDailyStudyPlanQuery: IRequest<List<StudyPlanBean>>
    {
        public int UserId { get; set; }
        public int? SubjectId { get; set; } // 可选参数，指定科目
        public DateTime? Date { get; set; } // 可选参数，指定日期
    }

    public class GetDailyStudyPlanQueryHandler : IRequestHandler<GetDailyStudyPlanQuery, List<StudyPlanBean>>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly IMapper _mapper;

        public GetDailyStudyPlanQueryHandler(
            IStudyPlanRepository studyPlanRepository, 
            IStudyRecordRepository studyRecordRepository,
            IMapper mapper)
        {
            _studyPlanRepository = studyPlanRepository;
            _studyRecordRepository = studyRecordRepository;
            _mapper = mapper;
        }

        public async Task<List<StudyPlanBean>> Handle(GetDailyStudyPlanQuery request, CancellationToken cancellationToken)
        {
            var targetDate = request.Date ?? DateTime.Today;

            // 首先更新所有过期计划的状态
            await _studyPlanRepository.UpdatePlansActiveStatusAsync();

            // 获取当天的学习计划
            List<StudyPlan> plans;
            if (request.SubjectId.HasValue)
            {
                // 如果指定了科目，获取该科目的计划
                var plan = await _studyPlanRepository.GetTodayPlanBySubjectAsync(
                    request.UserId, request.SubjectId.Value, targetDate);
                
                if (plan == null)
                {
                    return new List<StudyPlanBean>();
                }
                
                plans = new List<StudyPlan> { plan };
            }
            else
            {
                // 否则获取所有科目的计划
                plans = await _studyPlanRepository.GetTodayPlansForAllSubjectsAsync(request.UserId, targetDate);
                
                if (plans == null || !plans.Any())
                {
                    return new List<StudyPlanBean>();
                }
            }

            // 获取当天的学习记录，用于计算完成情况
            var todayRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.UserId, targetDate.Date, targetDate.Date);
            var recordsList = todayRecords.ToList();

            // 计算每个科目当天已完成的学习分钟数
            var subjectCompletedMinutes = recordsList
                .GroupBy(r => r.SubjectId)
                .ToDictionary(
                    g => g.Key, 
                    g => g.Sum(r => r.StudyMinutes)
                );

            // 映射到DTO并填充附加信息
            var result = _mapper.Map<List<StudyPlanBean>>(plans);
            foreach (var planBean in result)
            {
                // 设置科目名称
                var plan = plans.FirstOrDefault(p => p.Id == planBean.Id);
                if (plan?.Subject != null)
                {
                    planBean.SubjectName = plan.Subject.Name;
                }

                // 计算完成情况
                if (subjectCompletedMinutes.TryGetValue(planBean.SubjectId, out int completedMinutes))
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

            return result;
        }
    }
} 