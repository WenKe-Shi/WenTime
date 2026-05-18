using WenTime.Application.DTOS;
using WenTime.Core.Auth;
using Xunit;

namespace WenTime.Test
{
    public class AuthTest
    {
        private IWeChatAuthServices _service;
        public AuthTest(IWeChatAuthServices service)
        {
            _service = service;
        }

        [Fact]
        [InlineData("")]
        public async Task AuthAsync(string code)
        {
            var info = await _service.GetWeChatUserInfoAsync(code);
            Assert.NotNull(info.openid);
        }
    }
}