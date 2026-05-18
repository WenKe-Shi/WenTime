using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Enums;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    public interface IUserRepository:IBaseRepository<User>
    {
        Task<User> GetByUserNameAsync(string userName);
        Task<User> GetByWeChatOpenIdAsync(string openId);
        Task UpdateUserInfoAfterCheckin(int userId);
        
        /// <summary>
        /// 根据条件获取用户列表
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="status">用户状态</param>
        /// <param name="keyword">关键词</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns>用户列表和总数</returns>
        Task<(List<User> Users, int TotalCount)> GetUserListAsync(string? userType, string? status, string? keyword, int pageIndex, int pageSize);
    }
}
