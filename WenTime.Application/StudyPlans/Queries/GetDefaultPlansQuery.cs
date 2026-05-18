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
    public class GetDefaultPlansQuery : IRequest<List<StudyPlanBean>>
    {
        public int UserId { get; set; }

    }
    public class GetDefaultPlansQueryHandler : IRequestHandler<GetDefaultPlansQuery, List<StudyPlanBean>>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;

        public GetDefaultPlansQueryHandler(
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

        public async Task<List<StudyPlanBean>> Handle(GetDefaultPlansQuery request, CancellationToken cancellationToken)
        {
            // 获取用户的所有默认计划
            var defaultPlans = await _studyPlanRepository.GetDefaultPlansAsync(request.UserId);

            // 获取所有科目信息，用于填充科目名称
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);
            
            // 获取今日日期
            var today = DateTime.Today;
            
            // 获取当天的学习记录，用于计算完成情况
            var todayRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.UserId, today, today);
            var recordsList = todayRecords.ToList();
            
            // 计算每个科目当天已完成的学习分钟数
            var subjectCompletedMinutes = recordsList
                .GroupBy(r => r.SubjectId)
                .ToDictionary(
                    g => g.Key, 
                    g => g.Sum(r => r.StudyMinutes)
                );

            // 映射到DTO并填充附加信息
            var result = _mapper.Map<List<StudyPlanBean>>(defaultPlans);
            foreach (var plan in result)
            {
                // 设置科目名称
                if (subjectDict.ContainsKey(plan.SubjectId))
                {
                    plan.SubjectName = subjectDict[plan.SubjectId].Name;
                }
                
                // 计算完成情况
                if (subjectCompletedMinutes.TryGetValue(plan.SubjectId, out int completedMinutes))
                {
                    plan.CompletedMinutes = completedMinutes;
                    plan.ProgressPercentage = (int)Math.Min(100, Math.Round((double)completedMinutes / plan.DailyGoalMinutes * 100));
                    plan.IsCompleted = completedMinutes >= plan.DailyGoalMinutes;
                }
                else
                {
                    plan.CompletedMinutes = 0;
                    plan.ProgressPercentage = 0;
                    plan.IsCompleted = false;
                }
            }

            return result;
        }
    }
} 