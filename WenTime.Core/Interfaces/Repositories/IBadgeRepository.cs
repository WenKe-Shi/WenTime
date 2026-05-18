using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    /// <summary>
    /// Badge仓储接口
    /// </summary>
    public interface IBadgeRepository : IBaseRepository<Badge>
    {
        /// <summary>
        /// 根据条件类型获取所有徽章
        /// </summary>
        Task<IEnumerable<Badge>> GetBadgesByConditionTypeAsync(string conditionType);
        
        /// <summary>
        /// 根据条件类型和科目代码获取徽章
        /// </summary>
        Task<IEnumerable<Badge>> GetBadgesByConditionTypeAndSubjectAsync(string conditionType, string subjectCode);
    }
} 