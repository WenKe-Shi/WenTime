using MediatR;
using System;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users.Commands
{
    /// <summary>
    /// 重置用户数据命令
    /// </summary>
    public record ResetUserDataCommand : IRequest<UserBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; init; }
        
        /// <summary>
        /// 执行操作的管理员ID
        /// </summary>
        public int AdminId { get; init; }
        
        /// <summary>
        /// 是否重置学习记录
        /// </summary>
        public bool ResetStudyRecords { get; init; }
        
        /// <summary>
        /// 是否重置学习计划
        /// </summary>
        public bool ResetStudyPlans { get; init; }
        
        /// <summary>
        /// 是否重置徽章
        /// </summary>
        public bool ResetBadges { get; init; }
    }
} 