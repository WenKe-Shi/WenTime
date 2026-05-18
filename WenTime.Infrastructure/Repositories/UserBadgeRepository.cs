using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Repositories
{
    /// <summary>
    /// UserBadge仓储实现
    /// </summary>
    public class UserBadgeRepository : BaseRepository<UserBadge>, IUserBadgeRepository
    {
        private readonly AppDbContext _context;

        public UserBadgeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<UserBadge> GetByIdAsync(int userBadgeId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .FirstOrDefaultAsync(ub => ub.Id == userBadgeId);
        }

        public async Task<List<UserBadge>> GetByUserIdAsync(int userId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .Where(ub => ub.UserID == userId)
                .ToListAsync();
        }

        public async Task<UserBadge> GetByUserAndBadgeIdAsync(int userId, int badgeId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .FirstOrDefaultAsync(ub => ub.UserID == userId && ub.BadgeID == badgeId);
        }

        public async Task<List<UserBadge>> GetInProgressBadgesByUserIdAsync(int userId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .Where(ub => ub.UserID == userId && !ub.AcquiredDate.HasValue)
                .ToListAsync();
        }

        public async Task UpdateProgressAsync(int userId, int badgeId, int progress)
        {
            var userBadge = await GetByUserAndBadgeIdAsync(userId, badgeId);
            
            if (userBadge == null)
            {
                userBadge = new UserBadge
                {
                    UserID = userId,
                    BadgeID = badgeId,
                    CurrentProgress = progress
                };
                
                await _context.UserBadges.AddAsync(userBadge);
            }
            else
            {
                userBadge.CurrentProgress = progress;
                _context.UserBadges.Update(userBadge);
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task AcquireBadgeAsync(int userId, int badgeId)
        {
            var userBadge = await GetByUserAndBadgeIdAsync(userId, badgeId);
            
            if (userBadge == null)
            {
                userBadge = new UserBadge
                {
                    UserID = userId,
                    BadgeID = badgeId,
                    CurrentProgress = 0,
                    AcquiredDate = DateTime.Now
                };
                
                await _context.UserBadges.AddAsync(userBadge);
            }
            else if (!userBadge.AcquiredDate.HasValue)
            {
                userBadge.AcquiredDate = DateTime.Now;
                _context.UserBadges.Update(userBadge);
            }
            
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 获取用户的特定徽章
        /// </summary>
        public async Task<UserBadge> GetUserBadgeAsync(int userId, int badgeId)
        {
            return await _context.UserBadges
                .FirstOrDefaultAsync(ub => ub.UserID == userId && ub.BadgeID == badgeId && !ub.IsDeleted);
        }

        /// <summary>
        /// 获取用户的所有徽章
        /// </summary>
        public async Task<IEnumerable<UserBadge>> GetUserBadgesAsync(int userId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .Where(ub => ub.UserID == userId && !ub.IsDeleted)
                .OrderBy(ub => ub.Badge.ConditionValue)
                .ToListAsync();
        }

        /// <summary>
        /// 获取用户已获得的徽章
        /// </summary>
        public async Task<IEnumerable<UserBadge>> GetUserAcquiredBadgesAsync(int userId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .Where(ub => ub.UserID == userId && ub.AcquiredDate != null && !ub.IsDeleted)
                .OrderByDescending(ub => ub.AcquiredDate)
                .ToListAsync();
        }

        /// <summary>
        /// 获取用户未获得的徽章
        /// </summary>
        public async Task<IEnumerable<UserBadge>> GetUserUnacquiredBadgesAsync(int userId)
        {
            return await _context.UserBadges
                .Include(ub => ub.Badge)
                .Where(ub => ub.UserID == userId && ub.AcquiredDate == null && !ub.IsDeleted)
                .OrderBy(ub => ub.Badge.ConditionValue)
                .ToListAsync();
        }
    }
} 