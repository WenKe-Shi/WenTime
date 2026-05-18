using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Services
{
    /// <summary>
    /// 成就检查服务实现
    /// </summary>
    public class AchievementService : IAchievementService
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly IUserBadgeRepository _userBadgeRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        
        public AchievementService(
            IBadgeRepository badgeRepository,
            IUserBadgeRepository userBadgeRepository,
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository)
        {
            _badgeRepository = badgeRepository;
            _userBadgeRepository = userBadgeRepository;
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
        }
        
        /// <summary>
        /// 检查用户是否获得新成就
        /// </summary>
        public async Task<List<int>> CheckUserAchievementsAsync(int userId)
        {
            var newBadgeIds = new List<int>();
            
            // 检查连续打卡天数成就
            var streakDaysBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.STREAK_DAYS);
            newBadgeIds.AddRange(streakDaysBadges);
            
            // 检查总打卡天数成就
            var totalDaysBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.TOTAL_DAYS);
            newBadgeIds.AddRange(totalDaysBadges);
            
            // 检查总学习时长成就
            var totalMinutesBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.TOTAL_MINUTES);
            newBadgeIds.AddRange(totalMinutesBadges);
            
            // 检查单日学习时长成就
            var dailyMinutesBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.DAILY_MINUTES);
            newBadgeIds.AddRange(dailyMinutesBadges);
            
            return newBadgeIds.Distinct().ToList();
        }
        
        /// <summary>
        /// 检查特定类型的成就
        /// </summary>
        public async Task<List<int>> CheckSpecificAchievementAsync(int userId, AchievementConditionType conditionType)
        {
            var newBadgeIds = new List<int>();
            
            // 获取当前用户的统计数据
            int currentValue = 0;
            
            switch (conditionType)
            {
                case AchievementConditionType.STREAK_DAYS:
                    currentValue = await _studyRecordRepository.GetCurrentStreakDaysAsync(userId, DateTime.Today);
                    break;
                    
                case AchievementConditionType.TOTAL_DAYS:
                    currentValue = await _studyRecordRepository.GetTotalStudyDaysAsync(userId);
                    break;
                    
                case AchievementConditionType.TOTAL_MINUTES:
                    currentValue = await _studyRecordRepository.GetTotalStudyMinutesAsync(userId);
                    break;
                    
                case AchievementConditionType.DAILY_MINUTES:
                    // 获取用户最大单日学习时长
                    currentValue = await _studyRecordRepository.GetMaxDailyStudyMinutesAsync(userId);
                    break;
                    
                default:
                    return newBadgeIds;
            }
            
            // 获取该类型的所有成就
            var badges = await _badgeRepository.GetBadgesByConditionTypeAsync(conditionType.ToString());
            
            // 检查并更新每个成就
            foreach (var badge in badges)
            {
                // 检查用户是否已获得该成就
                var userBadge = await _userBadgeRepository.GetUserBadgeAsync(userId, badge.Id);
                
                if (userBadge == null)
                {
                    // 用户还没有这个成就，创建记录
                    userBadge = new UserBadge
                    {
                        UserID = userId,
                        BadgeID = badge.Id,
                        CurrentProgress = currentValue,
                        AcquiredDate = null
                    };
                    
                    await _userBadgeRepository.AddAsync(userBadge);
                }
                else
                {
                    // 更新进度
                    userBadge.CurrentProgress = currentValue;
                    _userBadgeRepository.Update(userBadge);
                }
                
                // 检查是否达成成就
                if (userBadge.AcquiredDate == null && currentValue >= badge.ConditionValue)
                {
                    // 达成成就
                    userBadge.AcquiredDate = DateTime.Now;
                    _userBadgeRepository.Update(userBadge);
                    
                    // 添加到新获得的成就列表
                    newBadgeIds.Add(badge.Id);
                }
            }
            
            await _userBadgeRepository.SaveChangesAsync();
            return newBadgeIds;
        }
        
        /// <summary>
        /// 在用户打卡后检查成就
        /// </summary>
        public async Task<List<int>> CheckAchievementsAfterCheckinAsync(int userId, int subjectId, int studyMinutes)
        {
            var newBadgeIds = new List<int>();
            
            // 检查连续打卡天数和总打卡天数成就
            var streakDaysBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.STREAK_DAYS);
            newBadgeIds.AddRange(streakDaysBadges);
            
            var totalDaysBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.TOTAL_DAYS);
            newBadgeIds.AddRange(totalDaysBadges);
            
            // 检查总学习时长成就
            var totalMinutesBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.TOTAL_MINUTES);
            newBadgeIds.AddRange(totalMinutesBadges);
            
            // 检查单日学习时长成就
            var dailyMinutesBadges = await CheckSpecificAchievementAsync(userId, AchievementConditionType.DAILY_MINUTES);
            newBadgeIds.AddRange(dailyMinutesBadges);
            
            return newBadgeIds.Distinct().ToList();
        }
    }
} 