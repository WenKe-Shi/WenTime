namespace WenTime.Core.Models
{
    /// <summary>
    /// 成就条件类型
    /// </summary>
    public enum AchievementConditionType
    {
        /// <summary>
        /// 连续打卡天数
        /// </summary>
        STREAK_DAYS,
        
        /// <summary>
        /// 总打卡天数
        /// </summary>
        TOTAL_DAYS,
        
        /// <summary>
        /// 科目学习时长（分钟）
        /// </summary>
        SUBJECT_MINUTES,

        /// <summary>
        /// 总学习时长（分钟）
        /// </summary>
        TOTAL_MINUTES,

        /// <summary>
        /// 每日学习时长（分钟）
        /// </summary>
        DAILY_MINUTES,
    }
} 