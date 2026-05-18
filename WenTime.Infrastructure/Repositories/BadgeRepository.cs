using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Repositories
{
    /// <summary>
    /// Badge仓储实现
    /// </summary>
    public class BadgeRepository : BaseRepository<Badge>, IBadgeRepository
    {
        private readonly AppDbContext _context;

        public BadgeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Badge> GetByIdAsync(int badgeId)
        {
            return await _context.Badges.FirstOrDefaultAsync(b => b.Id == badgeId);
        }

        public async Task<List<Badge>> GetAllBadgesAsync()
        {
            return await _context.Badges.ToListAsync();
        }

        /// <summary>
        /// 根据条件类型获取所有徽章
        /// </summary>
        public async Task<IEnumerable<Badge>> GetBadgesByConditionTypeAsync(string conditionType)
        {
            return await _context.Badges
                .Where(b => b.ConditionType == conditionType && !b.IsDeleted)
                .OrderBy(b => b.ConditionValue)
                .ToListAsync();
        }

        /// <summary>
        /// 根据条件类型和科目代码获取徽章
        /// </summary>
        public async Task<IEnumerable<Badge>> GetBadgesByConditionTypeAndSubjectAsync(string conditionType, string subjectCode)
        {
            return await _context.Badges
                .Where(b => b.ConditionType == conditionType && b.SubjectCode == subjectCode && !b.IsDeleted)
                .OrderBy(b => b.ConditionValue)
                .ToListAsync();
        }

        public async Task<List<Badge>> GetBadgesBySubjectCodeAsync(string subjectCode)
        {
            return await _context.Badges
                .Where(b => b.SubjectCode == subjectCode)
                .ToListAsync();
        }
    }
} 