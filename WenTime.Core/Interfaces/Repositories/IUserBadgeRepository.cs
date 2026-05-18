using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    /// <summary>
    /// UserBadge仓储接口
    /// </summary>
    public interface IUserBadgeRepository : IBaseRepository<UserBadge>
    {
        /// <summary>
        /// 获取用户的特定徽章
        /// </summary>
        Task<UserBadge> GetUserBadgeAsync(int userId, int badgeId);
        
        /// <summary>
        /// 获取用户的所有徽章
        /// </summary>
        Task<IEnumerable<UserBadge>> GetUserBadgesAsync(int userId);
        
        /// <summary>
        /// 获取用户已获得的徽章
        /// </summary>
        Task<IEnumerable<UserBadge>> GetUserAcquiredBadgesAsync(int userId);
        
        /// <summary>
        /// 获取用户未获得的徽章
        /// </summary>
        Task<IEnumerable<UserBadge>> GetUserUnacquiredBadgesAsync(int userId);

        Task AcquireBadgeAsync(int userId, int badgeId);

        Task UpdateProgressAsync(int userId, int badgeId, int progress);
        Task<List<UserBadge>> GetInProgressBadgesByUserIdAsync(int userId);
        Task<UserBadge> GetByUserAndBadgeIdAsync(int userId, int badgeId);

        Task<List<UserBadge>> GetByUserIdAsync(int userId);

    }
} 