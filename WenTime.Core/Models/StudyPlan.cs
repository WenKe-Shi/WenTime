using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 学习计划表
    /// </summary>
    public class StudyPlan : BaseEntity
    {
        public int UserId {  get; set; }
        public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; }
        public int DailyGoalMinutes {  get; set; }//每日学习分钟数

        public DateTime StartDate { get; set; }//开始时间
        public DateTime EndDate { get; set; }//结束时间
        public string? TimeZone { get; set; }//时区
        public int Priority {  get; set; }//优先级，今日计划中统计优先级最高的
        public bool IsActive { get; set; }//是否激活
        public bool IsDefault { get; set; }//是否默认计划，当没有有效时间范围内的计划时使用

    }
}
