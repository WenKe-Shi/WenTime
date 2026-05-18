using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Queries
{
    /// <summary>
    /// 获取所有用户查询
    /// </summary>
    public record GetAllQuery : IRequest<IEnumerable<UserBean>>
    {
        /// <summary>
        /// 管理员ID，用于验证是否有权限查看所有用户
        /// </summary>
        public int AdminId { get; init; }
    }
}
