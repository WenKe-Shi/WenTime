using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    public class UserTotalStudyStatisticsBean
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 总学习分钟数
        /// </summary>
        public int TotalStudyMinutes { get; set; }

        /// <summary>
        /// 总打卡天数
        /// </summary>
        public int TotalCompletedDays { get; set; }

        /// <summary>
        /// 当前连续打卡天数
        /// </summary>
        public int CurrentStreakDays { get; set; }

        /// <summary>
        /// 最长连续打卡天数
        /// </summary>
        public int MaxStreakDays { get; set; }

        /// <summary>
        /// 首次打卡日期
        /// </summary>
        public DateTime? FirstStudyDate { get; set; }

        /// <summary>
        /// 最后打卡日期
        /// </summary>
        public DateTime? LastStudyDate { get; set; }

        /// <summary>
        /// 各科目学习时间（分钟）
        /// </summary>
        public Dictionary<string, int> SubjectMinutes { get; set; } = new Dictionary<string, int>();
        
        /// <summary>
        /// 用户获得的徽章列表
        /// </summary>
        public List<UserBadgeBean> Badges { get; set; } = new List<UserBadgeBean>();
    }
} 