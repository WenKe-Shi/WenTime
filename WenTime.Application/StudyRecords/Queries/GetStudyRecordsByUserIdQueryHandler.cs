using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;

namespace WenTime.Application.StudyRecords.Queries
{
    public class GetStudyRecordsByUserIdQueryHandler : IRequestHandler<GetStudyRecordsByUserIdQuery, IEnumerable<StudyRecordBean>>
    {
        private readonly IStudyRecordRepository _repository;
        private IMapper _mapper;
        public GetStudyRecordsByUserIdQueryHandler(IStudyRecordRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<StudyRecordBean>> Handle(GetStudyRecordsByUserIdQuery request, CancellationToken cancellationToken)
        {
            var studyRecords = await _repository.SelectAllByUserIdAsync(request.userId);
            var resultList = new List<StudyRecordBean>();
            foreach (var record in studyRecords)
            {
                var bean = _mapper.Map<StudyRecordBean>(record);
                bean.SubjectName = record.Subject != null ?record.Subject.Name : string.Empty;
                resultList.Add(bean);
            }
            return resultList;
        }
    }
}
