using MediatR;
using System;
using System.Collections.Generic;
using WenTime.Application.DTOS;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Queries
{
    /// <summary>
    /// 获取用户列表查询
    /// </summary>
    public class GetUserListQuery : IRequest<(List<UserBean> Users, int TotalCount)>
    {
        /// <summary>
        /// 执行操作的管理员ID
        /// </summary>
        public int AdminId { get; set; }
        
        /// <summary>
        /// 用户类型筛选：null返回所有类型
        /// </summary>
        public string? UserType { get; set; }
        
        /// <summary>
        /// 用户状态筛选：null返回所有状态
        /// </summary>
        public string? Status { get; set; }
        
        /// <summary>
        /// 搜索关键词（匹配用户名）
        /// </summary>
        public string? Keyword { get; set; }
        
        /// <summary>
        /// 页码（从1开始）
        /// </summary>
        public int PageIndex { get; set; } = 1;
        
        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
} 