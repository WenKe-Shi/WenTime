using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyPlans.Commands
{
    public class CreateStudyPlanCommand : IRequest<StudyPlanBean>
    {
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public int DailyGoalMinutes { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? TimeZone { get; set; }
        public int Priority { get; set; } = 0;
        public bool? IsActive { get; set; } = true;
        public bool? IsDefault { get; set; } = false;
    }

    public class CreateStudyPlanCommandHandler : IRequestHandler<CreateStudyPlanCommand, StudyPlanBean>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public CreateStudyPlanCommandHandler(
            IStudyPlanRepository studyPlanRepository, 
            IUserRepository userRepository,
            IMapper mapper)
        {
            _studyPlanRepository = studyPlanRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<StudyPlanBean> Handle(CreateStudyPlanCommand request, CancellationToken cancellationToken)
        {
            if (request.StartDate > request.EndDate)
            {
                throw new ValidationException("开始日期不能晚于结束日期");
            }

            if (request.DailyGoalMinutes <= 0)
            {
                throw new ValidationException("每日学习分钟数必须大于0");
            }

            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法创建学习计划");
            }

            var studyPlan = new StudyPlan
            {
                UserId = request.UserId,
                SubjectId = request.SubjectId,
                DailyGoalMinutes = request.DailyGoalMinutes,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TimeZone = request.TimeZone,
                Priority = request.Priority,
                IsActive = true,
                IsDefault = request.IsDefault.HasValue?request.IsDefault.Value:false,
            };

            // 如果不是默认计划，检查是否有时间重叠
            if (!studyPlan.IsDefault)
            {
                var hasOverlap = await _studyPlanRepository.HasOverlappingPlansAsync(studyPlan);
                if (hasOverlap)
                {
                    // 如果有重叠，获取当前同一用户同一科目下的最高优先级
                    var activePlans = await _studyPlanRepository.GetAllActivePlansAsync(request.UserId);
                    var maxPriority = activePlans
                        .Where(p => p.SubjectId == request.SubjectId)
                        .Select(p => p.Priority)
                        .DefaultIfEmpty(0)
                        .Max();
                    
                    // 将当前计划的优先级设置为最高优先级+1
                    studyPlan.Priority = maxPriority + 1;
                }
            }

            await _studyPlanRepository.AddAsync(studyPlan);
            await _studyPlanRepository.SaveChangesAsync();

            return _mapper.Map<StudyPlanBean>(studyPlan);
        }
    }
} 