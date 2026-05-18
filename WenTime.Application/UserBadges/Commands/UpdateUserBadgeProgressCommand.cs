using AutoMapper;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;

namespace WenTime.Application.UserBadges.Commands
{
    public class UpdateUserBadgeProgressCommand : IRequest<UserBadgeBean>
    {
        public int UserID { get; set; }
        public int BadgeID { get; set; }
        public int Progress { get; set; }
    }

    public class UpdateUserBadgeProgressCommandHandler : IRequestHandler<UpdateUserBadgeProgressCommand, UserBadgeBean>
    {
        private readonly IUserBadgeRepository _userBadgeRepository;
        private readonly IBadgeRepository _badgeRepository;
        private readonly IMapper _mapper;

        public UpdateUserBadgeProgressCommandHandler(
            IUserBadgeRepository userBadgeRepository,
            IBadgeRepository badgeRepository,
            IMapper mapper)
        {
            _userBadgeRepository = userBadgeRepository;
            _badgeRepository = badgeRepository;
            _mapper = mapper;
        }

        public async Task<UserBadgeBean> Handle(UpdateUserBadgeProgressCommand request, CancellationToken cancellationToken)
        {
            // 更新进度
            await _userBadgeRepository.UpdateProgressAsync(request.UserID, request.BadgeID, request.Progress);

            // 获取徽章信息
            var badge = await _badgeRepository.GetByIdAsync(request.BadgeID);

            // 检查是否满足成就条件
            if (request.Progress >= badge.ConditionValue)
            {
                await _userBadgeRepository.AcquireBadgeAsync(request.UserID, request.BadgeID);
            }

            var userBadge = await _userBadgeRepository.GetByUserAndBadgeIdAsync(request.UserID, request.BadgeID);
            return _mapper.Map<UserBadgeBean>(userBadge);
        }
    }
} 