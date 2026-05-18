using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.Users.Queries;
using WenTime.Core.Models;
using WenTime.Core.Interfaces;
using WenTime.Application.DTOS;
using AutoMapper;
using WenTime.Core.Exceptions;
using WenTime.Core.Enums;

namespace WenTime.Application.Users
{
    public class GetAllQueryHandler : IRequestHandler<GetAllQuery, IEnumerable<UserBean>>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public GetAllQueryHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<UserBean>> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            // 验证请求来自管理员
            var admin = await _repository.GetByIdAsync(request.AdminId);
            if (admin == null)
            {
                throw new ResourceNotFoundException("管理员不存在");
            }
            
            if (admin.UserType != "SuperAdmin" && admin.UserType != "Admin")
            {
                throw new ForbiddenException("没有权限执行此操作");
            }

            // 获取所有用户
            var allUsers = await _repository.GetAllAsync();
            
            // 对于普通管理员，只能看到普通用户
            if (admin.UserType == "Admin")
            {
                allUsers = allUsers.Where(u => u.UserType == "User").ToList();
            }
            
            // 只返回Active状态的用户
            var activeUsers = allUsers.Where(u => u.Status == UserStatusType.Active).ToList();
            
            // 映射到DTO
            var result = new List<UserBean>();
            foreach (var user in activeUsers)
            {
                var dto = _mapper.Map<UserBean>(user);
                result.Add(dto);
            }
            return result;
        }
    }
}
