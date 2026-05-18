using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;

namespace WenTime.Application.Subjects.Commands
{
    public class CreateSubjectCommand : IRequest<int> 
    {
        public int UserId { get; set; }
        public string SubjectName { get; set; }
        public string? SubjectCode { get; set; }
    }

}
