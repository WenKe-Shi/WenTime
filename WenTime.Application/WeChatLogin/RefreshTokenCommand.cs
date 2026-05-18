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
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.WeChatLogin
{
    public record RefreshTokenCommand(int userId):IRequest<WeChatLoginResultBean>;

    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, WeChatLoginResultBean>
    {
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly JwtSettings _jwtSettings;
        private readonly IUserRepository _userRepository;

        public RefreshTokenCommandHandler(IJwtTokenGenerator tokenGenerator, IOptions<JwtSettings> jwtSettings, IUserRepository userRepository)
        {
            _tokenGenerator = tokenGenerator;
            _jwtSettings = jwtSettings.Value;
            _userRepository = userRepository;
        }

        public async Task<WeChatLoginResultBean> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var token = _tokenGenerator.GenerateToken(request.userId);
            var expires = _jwtSettings.ExpiryHours * 60 * 60;
            var user = await _userRepository.GetByIdAsync(request.userId);
            var userInfo = new UserBean
            {
                UserName = user.UserName,
                AvatarUrl = user.AvatarUrl,
                TargetMajor = user.TargetMajor,
                TargetSchool = user.TargetSchool,
                ExamDate = user.ExamDate,
                DailyStudyGoal = user.DailyStudyGoal,
                CurrentContinuousDays = user.CurrentContinuousDays,
                MaxContinuousDays = user.MaxContinuousDays,
                LastCheckinDate = user.LastCheckinDate,
                Id = user.Id
            };
            return new WeChatLoginResultBean { Token = token, Expire = expires.ToString(), UserInfo = userInfo, RenewTime = DateTime.Now.AddHours(1.8) };
        }
    }

}
