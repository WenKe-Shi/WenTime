using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class SubjectBean:BaseDTO
    {
        public string Name { get; set; }
        public string Code {  get; set; }

        public int UserId {  get; set; }
    }
}
