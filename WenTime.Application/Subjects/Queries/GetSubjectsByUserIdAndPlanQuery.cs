using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;

namespace WenTime.Application.Subjects.Queries
{
    public record GetSubjectsByUserIdAndPlanQuery(int userId) : IRequest<IEnumerable<SubjectBean>>;

    public class GetSubjectsByUserIdAndPlanQueryHandler : IRequestHandler<GetSubjectsByUserIdAndPlanQuery, IEnumerable<SubjectBean>>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IMapper _mapper;
        public GetSubjectsByUserIdAndPlanQueryHandler(ISubjectRepository subjectRepository, IStudyPlanRepository studyPlanRepository, IMapper mapper)
        {
            _subjectRepository = subjectRepository;
            _studyPlanRepository = studyPlanRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<SubjectBean>> Handle(GetSubjectsByUserIdAndPlanQuery request, CancellationToken cancellationToken)
        {
            var result = new List<SubjectBean>();
            
            // 获取所有活跃的学习计划（已排除删除的计划，在Repository实现中已处理）
            var plans = await _studyPlanRepository.GetAllActivePlansAsync(request.userId);
            
            // 如果没有活跃计划，直接返回空列表
            if (plans == null || !plans.Any())
            {
                return result;
            }
            
            // 获取活跃计划关联的所有科目ID
            var subjectIds = plans.Select(t => t.SubjectId).Distinct().ToList();
            
            // 如果没有有效的科目ID，直接返回空列表
            if (!subjectIds.Any())
            {
                return result;
            }
            
            // 获取科目详情
            var subjects = await _subjectRepository.GetSubjectsByIdsAsync(subjectIds);
            
            // 过滤已删除的科目
            var activeSubjects = subjects.Where(s => !s.IsDeleted).ToList();
            
            // 映射到DTO并返回结果
            foreach (var item in activeSubjects)
            {
                var dto = _mapper.Map<SubjectBean>(item);
                result.Add(dto);
            }
            
            return result;
        }
    }
}
