using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyRecords.Queries
{
    public class GetStudyRecordByIdQueryHandler : IRequestHandler<GetStudyRecordByIdQuery, StudyRecordBean>
    {
        private readonly IStudyRecordRepository _repository;
        private IMapper _mapper;
        public GetStudyRecordByIdQueryHandler(IStudyRecordRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<StudyRecordBean> Handle(GetStudyRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var studyRecord = await _repository.GetByIdAsync(request.Id);
            
            if (studyRecord == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的学习记录");
            }
            
            var dto = _mapper.Map<StudyRecordBean>(studyRecord);
            return dto;
        }
    }
}
