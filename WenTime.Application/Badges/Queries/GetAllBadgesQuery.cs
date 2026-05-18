using AutoMapper;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;

namespace WenTime.Application.Badges.Queries
{
    public class GetAllBadgesQuery : IRequest<List<BadgeBean>> { }
    public class GetAllBadgesQueryHandler : IRequestHandler<GetAllBadgesQuery, List<BadgeBean>>
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly IMapper _mapper;

        public GetAllBadgesQueryHandler(IBadgeRepository badgeRepository, IMapper mapper)
        {
            _badgeRepository = badgeRepository;
            _mapper = mapper;
        }

        public async Task<List<BadgeBean>> Handle(GetAllBadgesQuery request, CancellationToken cancellationToken)
        {
            var badges = await _badgeRepository.GetAllAsync();
            return _mapper.Map<List<BadgeBean>>(badges);
        }
    }
} 