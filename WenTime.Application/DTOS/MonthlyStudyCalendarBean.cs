using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    /// <summary>
    /// 月度学习日历数据
    /// </summary>
    public class MonthlyStudyCalendarBean
    {
        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }
        
        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }
        
        /// <summary>
        /// 每日学习状态
        /// </summary>
        public List<DailyStudyStatus> Days { get; set; } = new List<DailyStudyStatus>();
    }
    
    /// <summary>
    /// 每日学习状态
    /// </summary>
    public class DailyStudyStatus
    {
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// 是否已打卡
        /// </summary>
        public bool HasCheckedIn { get; set; }
        
        /// <summary>
        /// 总学习分钟数
        /// </summary>
        public int TotalMinutes { get; set; }
    }
} 