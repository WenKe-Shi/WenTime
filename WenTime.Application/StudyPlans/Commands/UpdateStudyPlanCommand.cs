using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;
using System.Linq;

namespace WenTime.Application.StudyPlans.Commands
{
    public class UpdateStudyPlanCommand : IRequest<StudyPlanBean>
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public int DailyGoalMinutes { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? TimeZone { get; set; }
        public int? Priority { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDefault { get; set; }
    }

    public class UpdateStudyPlanCommandHandler : IRequestHandler<UpdateStudyPlanCommand, StudyPlanBean>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IMapper _mapper;

        public UpdateStudyPlanCommandHandler(IStudyPlanRepository studyPlanRepository, IMapper mapper)
        {
            _studyPlanRepository = studyPlanRepository;
            _mapper = mapper;
        }

        public async Task<StudyPlanBean> Handle(UpdateStudyPlanCommand request, CancellationToken cancellationToken)
        {
            if (request.StartDate > request.EndDate)
            {
                throw new ValidationException("开始日期不能晚于结束日期");
            }

            if (request.DailyGoalMinutes <= 0)
            {
                throw new ValidationException("每日学习分钟数必须大于0");
            }

            var studyPlan = await _studyPlanRepository.GetByIdAsync(request.Id);
            if (studyPlan == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的学习计划");
            }

            if (studyPlan.UserId != request.UserId)
            {
                throw new ForbiddenException("无法修改其他用户的学习计划");
            }

            // 保存旧日期范围，仅用于记录
            var oldStartDate = studyPlan.StartDate;
            var oldEndDate = studyPlan.EndDate;

            // 更新计划属性
            studyPlan.SubjectId = request.SubjectId;
            studyPlan.DailyGoalMinutes = request.DailyGoalMinutes;
            studyPlan.StartDate = request.StartDate;
            studyPlan.EndDate = request.EndDate;
            studyPlan.TimeZone = !string.IsNullOrEmpty(request.TimeZone) ? request.TimeZone : studyPlan.TimeZone;
            studyPlan.Priority = request.Priority.HasValue ? request.Priority.Value : studyPlan.Priority;
            studyPlan.IsActive = request.IsActive.HasValue ? request.IsActive.Value : studyPlan.IsActive;
            studyPlan.IsDefault = request.IsDefault.HasValue ? request.IsDefault.Value : studyPlan.IsDefault;

            // 如果不是默认计划，且日期范围有更改，检查是否有重叠
            if ((request.IsDefault.HasValue && !request.IsDefault.Value) && (oldStartDate != request.StartDate || oldEndDate != request.EndDate))
            {
                var hasOverlap = await _studyPlanRepository.HasOverlappingPlansAsync(studyPlan);
                if (hasOverlap)
                {
                    // 如果有重叠，获取当前同一用户同一科目下的最高优先级
                    var activePlans = await _studyPlanRepository.GetAllActivePlansAsync(request.UserId);
                    var maxPriority = activePlans
                        .Where(p => p.SubjectId == request.SubjectId && p.Id != request.Id)
                        .Select(p => p.Priority)
                        .DefaultIfEmpty(0)
                        .Max();
                    
                    // 将当前计划的优先级设置为最高优先级+1
                    studyPlan.Priority = maxPriority + 1;
                }
            }

            _studyPlanRepository.Update(studyPlan);
            await _studyPlanRepository.SaveChangesAsync();

            return _mapper.Map<StudyPlanBean>(studyPlan);
        }
    }
} 