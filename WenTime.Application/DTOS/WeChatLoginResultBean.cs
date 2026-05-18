using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class WeChatLoginResultBean
    {
        public string Token {  get; set; }
        public UserBean UserInfo {  get; set; }

        public string Expire { get; set; }

        public DateTime RenewTime { get; set; }
    }
}
