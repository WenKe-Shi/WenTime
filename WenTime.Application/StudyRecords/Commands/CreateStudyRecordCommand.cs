using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;

namespace WenTime.Application.StudyRecords.Commands
{
    public record CreateStudyRecordCommand(StudyRecordBean studyRecord) : IRequest<long>;
}
