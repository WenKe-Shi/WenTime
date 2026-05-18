using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Application.Users.Queries
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserBean>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserByIdQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<UserBean> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            // 验证执行操作的是否为管理员
            var admin = await _userRepository.GetByIdAsync(request.adminId);
            if (admin == null)
            {
                throw new ResourceNotFoundException("管理员不存在");
            }

            if (admin.UserType != "SuperAdmin" && admin.UserType != "Admin")
            {
                throw new ForbiddenException("没有权限执行此操作");
            }

            // 获取要查询的的用户
            var user = await _userRepository.GetByIdAsync(request.userId);
            if (user == null)
                throw new ResourceNotFoundException($"找不到ID为{request.userId}的用户");

            // 普通管理员不能查看超级管理员或其他管理员的状态
            if (admin.UserType == UserType.Admin &&
                (user.UserType == UserType.SuperAdmin || user.UserType == UserType.Admin))
                throw new ForbiddenException("普通管理员无法查看超级管理员或其他管理员的状态");

            //返回User信息
            user = await _userRepository.GetByIdAsync(request.userId);
            return _mapper.Map<UserBean>(user);
        }
    }
}
