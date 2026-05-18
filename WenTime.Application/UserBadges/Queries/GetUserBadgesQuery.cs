using AutoMapper;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;

namespace WenTime.Application.UserBadges.Queries
{
    public class GetUserBadgesQuery : IRequest<List<UserBadgeBean>>
    {
        public int UserID { get; set; }
    }

    public class GetUserBadgesQueryHandler : IRequestHandler<GetUserBadgesQuery, List<UserBadgeBean>>
    {
        private readonly IUserBadgeRepository _userBadgeRepository;
        private readonly IMapper _mapper;

        public GetUserBadgesQueryHandler(IUserBadgeRepository userBadgeRepository, IMapper mapper)
        {
            _userBadgeRepository = userBadgeRepository;
            _mapper = mapper;
        }

        public async Task<List<UserBadgeBean>> Handle(GetUserBadgesQuery request, CancellationToken cancellationToken)
        {
            var userBadges = await _userBadgeRepository.GetByUserIdAsync(request.UserID);
            return _mapper.Map<List<UserBadgeBean>>(userBadges);
        }
    }
} 