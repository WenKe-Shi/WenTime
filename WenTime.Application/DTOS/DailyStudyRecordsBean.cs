using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    /// <summary>
    /// 某一天的详细打卡记录
    /// </summary>
    public class DailyStudyRecordsBean
    {
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// 打卡记录列表
        /// </summary>
        public List<StudyRecordDetailBean> Records { get; set; } = new List<StudyRecordDetailBean>();
    }
    
    /// <summary>
    /// 打卡记录详情
    /// </summary>
    public class StudyRecordDetailBean
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 科目ID
        /// </summary>
        public int SubjectId { get; set; }

        /// <summary>
        /// 科目名称
        /// </summary>
        public string SubjectName { get; set; }
        
        /// <summary>
        /// 打卡分钟数
        /// </summary>
        public int StudyMinutes { get; set; }
        
        /// <summary>
        /// 打卡日期
        /// </summary>
        public DateTime? StudyDate { get; set; }
        
        /// <summary>
        /// 打卡内容
        /// </summary>
        public string Content { get; set; }
        
        /// <summary>
        /// 是否番茄钟打卡
        /// </summary>
        public bool? IsTomatoClock { get; set; }
        
        /// <summary>
        /// 图片URL
        /// </summary>
        public string ImageUrl { get; set; }
        
        /// <summary>
        /// 是否为补打卡
        /// </summary>
        public bool IsMakeupRecord { get; set; }
        
        /// <summary>
        /// 补打卡原因或备注
        /// </summary>
        public string Comment { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Created { get; set; }
    }
} 