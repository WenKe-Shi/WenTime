using AutoMapper;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Badges.Commands
{
    public class CreateBadgeCommand : IRequest<BadgeBean>
    {
        public string BadgeName { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string ConditionType { get; set; }
        public int ConditionValue { get; set; }
        public string SubjectCode { get; set; }
        public int? Level { get; set; }
    }

    public class CreateBadgeCommandHandler : IRequestHandler<CreateBadgeCommand, BadgeBean>
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly IMapper _mapper;

        public CreateBadgeCommandHandler(IBadgeRepository badgeRepository, IMapper mapper)
        {
            _badgeRepository = badgeRepository;
            _mapper = mapper;
        }

        public async Task<BadgeBean> Handle(CreateBadgeCommand request, CancellationToken cancellationToken)
        {
            var badge = new Badge
            {
                Name = request.BadgeName,
                Description = request.Description,
                IconUrl = request.IconUrl,
                ConditionType = request.ConditionType,
                ConditionValue = request.ConditionValue,
                SubjectCode = request.SubjectCode,
                Level = request.Level
            };

            await _badgeRepository.AddAsync(badge);
            await _badgeRepository.SaveChangesAsync();

            return _mapper.Map<BadgeBean>(badge);
        }
    }
} 