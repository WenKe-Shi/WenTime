using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    /// <summary>
    /// 年/月/周学习统计数据
    /// </summary>
    public class StudyStatisticsPeriodBean
    {
        /// <summary>
        /// 科目分布数据
        /// </summary>
        public List<SubjectDistributionBean> SubjectDistribution { get; set; } = new List<SubjectDistributionBean>();
        
        /// <summary>
        /// 趋势数据
        /// </summary>
        public List<TrendDataBean> TrendData { get; set; } = new List<TrendDataBean>();
    }
    
    /// <summary>
    /// 科目分布数据
    /// </summary>
    public class SubjectDistributionBean
    {
        /// <summary>
        /// 科目名称
        /// </summary>
        public string SubjectName { get; set; }
        
        /// <summary>
        /// 学习分钟数
        /// </summary>
        public int Minutes { get; set; }
        
        /// <summary>
        /// 占比百分比
        /// </summary>
        public int Percentage { get; set; }
    }
    
    /// <summary>
    /// 趋势数据
    /// </summary>
    public class TrendDataBean
    {
        /// <summary>
        /// 星期几（周数据）
        /// </summary>
        public string DayOfWeek { get; set; }
        
        /// <summary>
        /// 几号（月数据）
        /// </summary>
        public int? Day { get; set; }
        
        /// <summary>
        /// 几月（年数据）
        /// </summary>
        public int? Month { get; set; }
        
        /// <summary>
        /// 学习分钟数
        /// </summary>
        public int Minutes { get; set; }
        
        /// <summary>
        /// 日期（用于排序）
        /// </summary>
        public DateTime Date { get; set; }
    }
} 