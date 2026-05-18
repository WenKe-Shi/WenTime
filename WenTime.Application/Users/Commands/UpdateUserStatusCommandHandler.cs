using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Commands
{
    public class UpdateUserStatusCommandHandler : IRequestHandler<UpdateUserStatusCommand, UserBean>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UpdateUserStatusCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserBean> Handle(UpdateUserStatusCommand request, CancellationToken cancellationToken)
        {
            // 验证管理员权限
            var admin = await _userRepository.GetByIdAsync(request.AdminId);
            if (admin == null)
                throw new ResourceNotFoundException("管理员不存在");

            if (admin.UserType != UserType.SuperAdmin && admin.UserType != UserType.Admin)
                throw new ForbiddenException("您没有更新用户状态的权限");

            // 获取要更新的用户
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");

            // 普通管理员不能修改超级管理员或其他管理员的状态
            if (admin.UserType == UserType.Admin && 
                (user.UserType == UserType.SuperAdmin || user.UserType == UserType.Admin))
                throw new ForbiddenException("普通管理员无法修改超级管理员或其他管理员的状态");

            // 验证状态是否有效
            string[] validStatuses = { "Active", "Inactive", "Locked" };
            if (!validStatuses.Contains(request.Status))
                throw new BusinessLogicException($"无效的用户状态: {request.Status}");

            // 更新用户状态
            user.Status = request.Status;
            
            // 保存更改
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            
            // 返回更新后的用户信息
            return _mapper.Map<UserBean>(user);
        }
    }
} 