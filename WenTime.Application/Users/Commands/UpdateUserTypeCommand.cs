using MediatR;
using System;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users.Commands
{
    /// <summary>
    /// 更新用户类型命令
    /// </summary>
    public record UpdateUserTypeCommand : IRequest<UserBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; init; }
        
        /// <summary>
        /// 用户类型：SuperAdmin, Admin, User
        /// </summary>
        public string UserType { get; init; }
        
        /// <summary>
        /// 执行操作的管理员ID
        /// </summary>
        public int AdminId { get; init; }
    }
} 