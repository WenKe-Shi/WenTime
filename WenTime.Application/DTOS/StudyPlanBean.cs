using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class StudyPlanBean : BaseDTO
    {
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public int DailyGoalMinutes { get; set; }//每日学习分钟数

        public DateTime StartDate { get; set; }//开始时间
        public DateTime EndDate { get; set; }//结束时间
        public string TimeZone { get; set; }//时区
        public int Priority { get; set; }//优先级，今日计划中统计优先级最高的
        public bool IsActive { get; set; }//是否激活计划
        public bool IsDefault { get; set; }//是否默认计划
        
        // 附加信息
        public string SubjectName { get; set; }//科目名称
        public int? CompletedMinutes { get; set; }//今日已完成分钟数
        public bool? IsCompleted { get; set; }//今日是否已完成
        public int? ProgressPercentage { get; set; }//完成进度百分比
    }
}
