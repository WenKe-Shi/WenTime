using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WenTime.Core;
using WenTime.Core.Auth;
using WenTime.Core.Exceptions;

namespace WenTime.Infrastructure.Services
{
    public class WeChatAuthService:IWeChatAuthServices
    {
        private readonly HttpClient _httpClient;
        private readonly WeChatSettings _settings;

        public WeChatAuthService(HttpClient httpClient, IOptions<WeChatSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<WeChatUserInfo> GetWeChatUserInfoAsync(string code)
        {
            // 调用微信接口（示例 URL）
            var response = await _httpClient.GetFromJsonAsync<WeChatUserInfo>(
                $"https://api.weixin.qq.com/sns/jscode2session?appid={_settings.AppId}&secret={_settings.AppSecret}&js_code={code}&grant_type=authorization_code");

            if (response == null || string.IsNullOrEmpty(response.openid ))
                throw new Core.Exceptions.AuthenticationFailedException("微信登录失败");

            return new WeChatUserInfo { openid = response.openid, session_key = response.session_key };
        }
    }
}
