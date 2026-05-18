using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    /// <summary>
    /// 用户当日打卡总结信息
    /// </summary>
    public class DailyStudySummaryBean
    {
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// 当日目标打卡总时间（分钟）
        /// </summary>
        public int TodayTotalGoalMinutes { get; set; }

        /// <summary>
        /// 当日已经完成打卡总时间（分钟）
        /// </summary>
        public int TodayTotalCompletedMinutes { get; set; }

        /// <summary>
        /// 打卡总天数
        /// </summary>
        public int TotalStudyDays { get; set; }
        
        /// <summary>
        /// 连续打卡天数
        /// </summary>
        public int StreakDays { get; set; }
        
        /// <summary>
        /// 当日是否已打卡
        /// </summary>
        public bool HasCheckedInToday { get; set; }

        /// <summary>
        /// 今日打卡次数
        /// </summary>
        public int CheckinCount { get; set; }

        /// <summary>
        /// 今日总体完成进度百分比
        /// </summary>
        public int CompletionPercentage { get; set; }

        /// <summary>
        /// 各科目学习进度
        /// </summary>
        public List<SubjectProgressBean> SubjectProgress { get; set; } = new List<SubjectProgressBean>();
    }

    /// <summary>
    /// 科目学习进度
    /// </summary>
    public class SubjectProgressBean
    {
        /// <summary>
        /// 科目Id
        /// </summary>
        public int SubjectId { get; set; }

        /// <summary>
        /// 科目名称
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// 目标分钟数
        /// </summary>
        public int GoalMinutes { get; set; }

        /// <summary>
        /// 已完成分钟数
        /// </summary>
        public int CompletedMinutes { get; set; }

        /// <summary>
        /// 完成百分比
        /// </summary>
        public int Percentage { get; set; }
    }
} 