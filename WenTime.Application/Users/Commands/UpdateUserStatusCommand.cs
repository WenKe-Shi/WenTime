using MediatR;
using System;
using WenTime.Application.DTOS;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Commands
{
    /// <summary>
    /// 更新用户状态命令
    /// </summary>
    public class UpdateUserStatusCommand : IRequest<UserBean>
    {
        /// <summary>
        /// 需要更新状态的用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 执行操作的管理员ID
        /// </summary>
        public int AdminId { get; set; }

        /// <summary>
        /// 新的用户状态
        /// </summary>
        public string Status { get; set; }
    }
} 