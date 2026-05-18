using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.Users.Queries;
using WenTime.Core.Interfaces;
using WenTime.Application.DTOS;
using AutoMapper;
using WenTime.Core.Exceptions;
using WenTime.Core.Models;
using WenTime.Core.Enums;

namespace WenTime.Application.Users
{
    public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, UserBean>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public GetByIdQueryHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<UserBean> Handle(GetByIdQuery request, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(request.Id);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的用户");
            }
            
            // 检查用户状态
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法访问");
            }
            
            return _mapper.Map<UserBean>(user);
        }
    }
}
