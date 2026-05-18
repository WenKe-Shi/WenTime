using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    public class WeeklyStudyPlanBean
    {
        public DateTime WeekStart { get; set; }
        public DateTime WeekEnd { get; set; }
        public List<StudyPlanBean> DailyPlans { get; set; }
        
        /// <summary>
        /// 本周计划学习总时间（分钟）
        /// </summary>
        public int TotalPlannedMinutes { get; set; }
        
        /// <summary>
        /// 本周已完成学习总时间（分钟）
        /// </summary>
        public int TotalCompletedMinutes { get; set; }
        
        /// <summary>
        /// 每天计划学习总时间（分钟）
        /// </summary>
        public Dictionary<string, int> DailyTotalPlannedMinutes { get; set; } = new Dictionary<string, int>();
        
        /// <summary>
        /// 每天已完成学习总时间（分钟）
        /// </summary>
        public Dictionary<string, int> DailyTotalCompletedMinutes { get; set; } = new Dictionary<string, int>();
    }
} 