using System.Collections.Generic;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 预定义的成就列表
    /// </summary>
    public static class PredefinedAchievements
    {
        /// <summary>
        /// 获取所有预定义的成就条件
        /// </summary>
        public static List<AchievementCondition> GetAllAchievements()
        {
            var achievements = new List<AchievementCondition>();
            
            // 添加连续打卡天数成就
            achievements.AddRange(GetStreakDaysAchievements());
            
            // 添加总打卡天数成就
            achievements.AddRange(GetTotalDaysAchievements());
            
            // 添加总学习时长成就
            achievements.AddRange(GetTotalMinutesAchievements());

            // 添加单日学习时长成就
            achievements.AddRange(GetDailyMinutesAchievements());
            
            return achievements;
        }
        
        /// <summary>
        /// 获取连续打卡天数成就
        /// </summary>
        public static List<AchievementCondition> GetStreakDaysAchievements()
        {
            return new List<AchievementCondition>
            {
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 3, level: 1),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 7, level: 2),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 14, level: 3),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 21, level: 4),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 30, level: 5),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 60, level: 6),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 100, level: 7),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 180, level: 8),
                new AchievementCondition(AchievementConditionType.STREAK_DAYS, 365, level: 9),
            };
        }
        
        /// <summary>
        /// 获取总打卡天数成就
        /// </summary>
        public static List<AchievementCondition> GetTotalDaysAchievements()
        {
            return new List<AchievementCondition>
            {
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 10, level: 1),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 30, level: 2),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 50, level: 3),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 100, level: 4),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 200, level: 5),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 300, level: 6),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 500, level: 7),
                new AchievementCondition(AchievementConditionType.TOTAL_DAYS, 1000, level: 8),
            };
        }
        
        /// <summary>
        /// 获取总学习时长成就
        /// </summary>
        public static List<AchievementCondition> GetTotalMinutesAchievements()
        {
            return new List<AchievementCondition>
            {
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 60, level: 1),       // 1小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 300, level: 2),      // 5小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 600, level: 3),      // 10小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 1800, level: 4),     // 30小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 3600, level: 5),     // 60小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 6000, level: 6),     // 100小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 12000, level: 7),    // 200小时
                new AchievementCondition(AchievementConditionType.TOTAL_MINUTES, 30000, level: 8),    // 500小时
            };
        }
        
        /// <summary>
        /// 获取科目学习时长成就
        /// </summary>
        public static List<AchievementCondition> GetSubjectMinutesAchievements(string subjectCode)
        {
            return new List<AchievementCondition>
            {
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 60, subjectCode, level: 1),     // 1小时
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 300, subjectCode, level: 2),    // 5小时
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 600, subjectCode, level: 3),    // 10小时
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 1800, subjectCode, level: 4),   // 30小时
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 3600, subjectCode, level: 5),   // 60小时
                new AchievementCondition(AchievementConditionType.SUBJECT_MINUTES, 6000, subjectCode, level: 6),   // 100小时
            };
        }

        /// <summary>
        /// 获取单日总学习时长成就
        /// </summary>
        public static List<AchievementCondition> GetDailyMinutesAchievements()
        {
            return new List<AchievementCondition>
            {
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 60, level: 1),       // 1小时
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 180, level: 2),      // 3小时
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 300, level: 3),      // 5小时
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 480, level: 4),      // 8小时
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 600, level: 5),      // 10小时
                new AchievementCondition(AchievementConditionType.DAILY_MINUTES, 720, level: 6),      // 12小时
            };
        }
    }
} 