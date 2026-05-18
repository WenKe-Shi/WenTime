using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    public class MonthlyStudyStatisticsBean : StudyStatisticsBean
    {
        /// <summary>
        /// 每日每个科目的学习时间（分钟），键为日期，值为科目名称和对应的分钟数
        /// </summary>
        public Dictionary<DateTime, Dictionary<string, int>> DailySubjectMinutes { get; set; } = new Dictionary<DateTime, Dictionary<string, int>>();
    }
} 