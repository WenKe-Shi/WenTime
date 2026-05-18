using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Commands
{
    public class UpdateUserTypeCommandHandler : IRequestHandler<UpdateUserTypeCommand, UserBean>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UpdateUserTypeCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserBean> Handle(UpdateUserTypeCommand request, CancellationToken cancellationToken)
        {
            // 验证执行操作的是否为超级管理员
            var admin = await _userRepository.GetByIdAsync(request.AdminId);
            if (admin == null)
            {
                throw new ResourceNotFoundException("管理员不存在");
            }
            
            // 只有超级管理员可以修改用户类型
            if (admin.UserType != "SuperAdmin")
            {
                throw new ForbiddenException("只有超级管理员可以修改用户类型");
            }
            
            // 获取要更新类型的用户
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"用户ID {request.UserId} 不存在");
            }
            
            // 验证用户类型值是否有效
            if (request.UserType != "SuperAdmin" && request.UserType != "Admin" && request.UserType != "User")
            {
                throw new ValidationException("无效的用户类型值，有效值为：SuperAdmin, Admin, User");
            }
            
            // 更新用户类型
            user.UserType = request.UserType;
            user.Updated = DateTime.Now;
            
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            
            return _mapper.Map<UserBean>(user);
        }
    }
} 