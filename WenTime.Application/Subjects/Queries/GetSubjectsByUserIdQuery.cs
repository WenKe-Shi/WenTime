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
    public record GetSubjectsByUserIdQuery(int userId):IRequest<IEnumerable<SubjectBean>>;

    public class GetSubjectsByUserIdQueryHandler : IRequestHandler<GetSubjectsByUserIdQuery, IEnumerable<SubjectBean>>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;
        public GetSubjectsByUserIdQueryHandler(ISubjectRepository subjectRepository, IMapper mapper)
        {
            _subjectRepository = subjectRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<SubjectBean>> Handle(GetSubjectsByUserIdQuery request, CancellationToken cancellationToken)
        {
            var result = new List<SubjectBean>();
            
            // 获取用户关联的科目列表和系统公共科目
            var userSubjects = await _subjectRepository.GetAllByUserIdAsync(request.userId);
            var commonSubjects = await _subjectRepository.GetAllByUserIdAsync(0); // 获取系统公共科目
            
            // 合并列表，避免重复
            var allSubjects = userSubjects.ToList();
            foreach (var subject in commonSubjects)
            {
                if (!allSubjects.Any(s => s.Id == subject.Id))
                {
                    allSubjects.Add(subject);
                }
            }
            
            // 映射为DTO
            foreach (var item in allSubjects)
            {
                var dto = _mapper.Map<SubjectBean>(item);
                result.Add(dto);
            }
            return result;
        }
    }
}
