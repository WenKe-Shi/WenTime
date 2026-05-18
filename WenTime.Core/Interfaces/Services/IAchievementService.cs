using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    /// <summary>
    /// 成就检查服务接口
    /// </summary>
    public interface IAchievementService
    {
        /// <summary>
        /// 检查用户是否获得新成就
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>新解锁的成就ID列表</returns>
        Task<List<int>> CheckUserAchievementsAsync(int userId);
        
        /// <summary>
        /// 检查特定类型的成就
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="conditionType">成就条件类型</param>
        /// <returns>新解锁的成就ID列表</returns>
        Task<List<int>> CheckSpecificAchievementAsync(int userId, AchievementConditionType conditionType);
        
        /// <summary>
        /// 在用户打卡后检查成就
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="subjectId">科目ID</param>
        /// <param name="studyMinutes">学习分钟数</param>
        /// <returns>新解锁的成就ID列表</returns>
        Task<List<int>> CheckAchievementsAfterCheckinAsync(int userId, int subjectId, int studyMinutes);
    }
} 