using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Queries
{
    public class GetUserListQueryHandler : IRequestHandler<GetUserListQuery, (List<UserBean> Users, int TotalCount)>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserListQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<(List<UserBean> Users, int TotalCount)> Handle(GetUserListQuery request, CancellationToken cancellationToken)
        {
            // 验证执行操作的是否为管理员
            var admin = await _userRepository.GetByIdAsync(request.AdminId);
            if (admin == null)
            {
                throw new ResourceNotFoundException("管理员不存在");
            }
            
            if (admin.UserType != "SuperAdmin" && admin.UserType != "Admin")
            {
                throw new ForbiddenException("没有权限执行此操作");
            }
            
            // 普通管理员只能查看普通用户
            string? filterUserType = request.UserType;
            if (admin.UserType == "Admin")
            {
                // 如果普通管理员请求查看所有用户类型或管理员类型，则限制为只查看普通用户
                if (string.IsNullOrEmpty(filterUserType) || filterUserType == "Admin" || filterUserType == "SuperAdmin")
                {
                    filterUserType = "User";
                }
            }
            
            // 获取用户列表
            var (users, totalCount) = await _userRepository.GetUserListAsync(
                filterUserType,
                request.Status,
                request.Keyword,
                request.PageIndex,
                request.PageSize
            );
            
            // 映射到DTO
            var userBeans = new List<UserBean>();
            foreach (var user in users)
            {
                userBeans.Add(_mapper.Map<UserBean>(user));
            }
            
            return (userBeans, totalCount);
        }
    }
} 