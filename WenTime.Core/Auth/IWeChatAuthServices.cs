using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Auth
{
    public interface IWeChatAuthServices
    {
        public Task<WeChatUserInfo> GetWeChatUserInfoAsync(string code);
    }
}
