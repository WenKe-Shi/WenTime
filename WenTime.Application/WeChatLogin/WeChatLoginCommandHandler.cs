using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core;
using WenTime.Core.Auth;
using WenTime.Core.Enums;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.WeChatLogin
{
    public class WeChatLoginCommandHandler : IRequestHandler<WeChatLoginCommand, WeChatLoginResultBean>
    {
        private readonly IWeChatAuthServices _wechatAuthService;
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly JwtSettings _jwtSettings;

        public WeChatLoginCommandHandler(
            IWeChatAuthServices wechatAuthService,
            IUserRepository userRepository,
            IJwtTokenGenerator tokenGenerator,
            IOptions<JwtSettings> jwtSettings)
        {
            _wechatAuthService = wechatAuthService;
            _userRepository = userRepository;
            _tokenGenerator = tokenGenerator;
            _jwtSettings = jwtSettings.Value;
        }
        public async Task<WeChatLoginResultBean> Handle(WeChatLoginCommand request, CancellationToken cancellationToken)
        {
            // 1. 调用微信接口获取 OpenID 和 SessionKey
            var wechatUser = await _wechatAuthService.GetWeChatUserInfoAsync(request.code);

            // 2. 根据 OpenID 查找或创建用户
            var user = await _userRepository.GetByWeChatOpenIdAsync(wechatUser.openid);
            if (user == null)
            {
                user = new User
                {
                    OpenId = wechatUser.openid,
                    UserId = Guid.NewGuid(),
                    UserName = request.username,
                    AvatarUrl = request.avatarurl,
                    UserType = UserType.User,
                    Status = UserStatusType.Active,
                    IsDeleted = false,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };
                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();
            }

            // 3. 生成 JWT 令牌
            var token = _tokenGenerator.GenerateToken(user.Id);
            var expires = _jwtSettings.ExpiryHours * 60 * 60;
            var userInfo = new UserBean
            {
                UserName = user.UserName,
                AvatarUrl = user.AvatarUrl,
                TargetMajor = user.TargetMajor,
                TargetSchool = user.TargetSchool,
                ExamDate = user.ExamDate,
                DailyStudyGoal = user.DailyStudyGoal,
                Id = user.Id,
                UserType = user.UserType,
                Status = user.Status,
                CurrentContinuousDays = user.CurrentContinuousDays,
                MaxContinuousDays = user.MaxContinuousDays,
                LastCheckinDate = user.LastCheckinDate,
            };
            return new WeChatLoginResultBean { Token = token, Expire = expires.ToString(), UserInfo = userInfo, RenewTime = DateTime.Now.AddHours(1.5) };
        }
    }
}
