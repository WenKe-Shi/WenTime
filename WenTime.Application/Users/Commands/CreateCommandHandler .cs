using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.Users.Commands;
using WenTime.Core.Models;
using WenTime.Core.Interfaces;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users
{
    public class CreateCommandHandler : IRequestHandler<CreateCommand, long>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        public CreateCommandHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<long> Handle(CreateCommand request, CancellationToken ct)
        {
            var user = _mapper.Map<User>(request);
            user.UserId = Guid.NewGuid();
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;
            await _repository.AddAsync(user);
            return user.Id;
        }
    }
}
