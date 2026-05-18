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
    public class GetAllSubjectsQueryHandler : IRequestHandler<GetAllSubjectsQuery, IEnumerable<SubjectBean>>
    {
        private readonly ISubjectRepository _repository;
        private IMapper _mapper;
        public GetAllSubjectsQueryHandler(ISubjectRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<SubjectBean>> Handle(GetAllSubjectsQuery request, CancellationToken cancellationToken)
        {
            var daos = await _repository.GetAllAsync();
            var result = new List<SubjectBean>();
            foreach (var item in daos)
            {
                var dto = _mapper.Map<SubjectBean>(item);
                result.Add(dto);
            }
            return result;
        }
    }
}
