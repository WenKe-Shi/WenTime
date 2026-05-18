using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class WeChatLoginBean
    {
        public string Code { get; set; }
        public string UserName { get; set; }
        public string AvatarUrl { get; set; }
    }
}
