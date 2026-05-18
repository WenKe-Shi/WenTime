using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;
using WenTime.Core.Exceptions;
using WenTime.Core.Enums;

namespace WenTime.Application.StudyPlans.Queries
{
    public record GetStudyPlanByUserIdQuery(int userId):IRequest<IEnumerable<StudyPlanBean>>;

    public class GetStudyPlanByUserIdQueryHandler : IRequestHandler<GetStudyPlanByUserIdQuery, IEnumerable<StudyPlanBean>>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetStudyPlanByUserIdQueryHandler(
            IStudyPlanRepository studyPlanRepository, 
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository, 
            IUserRepository userRepository,
            IMapper mapper)
        {
            _studyPlanRepository = studyPlanRepository;
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }
        
        public async Task<IEnumerable<StudyPlanBean>> Handle(GetStudyPlanByUserIdQuery request, CancellationToken cancellationToken)
        {
            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.userId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.userId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法访问");
            }
            
            // 首先更新所有过期计划的状态
            await _studyPlanRepository.UpdatePlansActiveStatusAsync();
            
            // 获取用户的所有活跃计划
            var plans = await _studyPlanRepository.GetAllActivePlansAsync(request.userId);
            
            // 获取当天的日期
            var today = DateTime.Today;
            
            // 获取当天的学习记录，用于计算完成情况
            var todayRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.userId, today, today);
            var recordsList = todayRecords.ToList();
            
            // 计算每个科目当天已完成的学习分钟数
            var subjectCompletedMinutes = recordsList
                .GroupBy(r => r.SubjectId)
                .ToDictionary(
                    g => g.Key, 
                    g => g.Sum(r => r.StudyMinutes)
                );
            
            // 获取所有科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.userId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);
            
            // 映射到DTO并填充附加信息
            var results = new List<StudyPlanBean>();
            foreach (var plan in plans)
            {
                var bean = _mapper.Map<StudyPlanBean>(plan);
                
                // 设置科目名称
                if (subjectDict.ContainsKey(plan.SubjectId))
                {
                    bean.SubjectName = subjectDict[plan.SubjectId].Name;
                }
                
                // 计算完成情况
                if (subjectCompletedMinutes.TryGetValue(plan.SubjectId, out int completedMinutes))
                {
                    bean.CompletedMinutes = completedMinutes;
                    bean.ProgressPercentage = (int)Math.Min(100, Math.Round((double)completedMinutes / plan.DailyGoalMinutes * 100));
                    bean.IsCompleted = completedMinutes >= plan.DailyGoalMinutes;
                }
                else
                {
                    bean.CompletedMinutes = 0;
                    bean.ProgressPercentage = 0;
                    bean.IsCompleted = false;
                }
                
                results.Add(bean);
            }
            
            return results;
        }
    }
}
