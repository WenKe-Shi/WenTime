using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;
using WenTime.Core.Exceptions;
using WenTime.Core.Enums;

namespace WenTime.Application.Users.Queries
{
    public class GetByUserNameQueryHandler : IRequestHandler<GetByUserNameQuery, UserBean>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public GetByUserNameQueryHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<UserBean> Handle(GetByUserNameQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByUserNameAsync(request.userName);

            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到用户名为{request.userName}的用户");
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
