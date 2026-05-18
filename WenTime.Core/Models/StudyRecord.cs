using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 学习记录表
    /// </summary>
    public class StudyRecord:BaseEntity
    {
        public int UserId {  get; set; }
        public int SubjectId {  get; set; }
        public Subject Subject { get; set; }
        public DateTime? StudyDate { get; set; }//学习时间
        public int StudyMinutes { get; set; }//有效学习分钟数
        public string Content {  get; set; }//学习内容
        public string ImageUrl {  get; set; }
        public bool IsTomatoClock {  get; set; }
        
        /// <summary>
        /// 是否为补打卡记录
        /// </summary>
        public bool IsMakeupRecord { get; set; }
        
        /// <summary>
        /// 补打卡原因或备注
        /// </summary>
        public string? Comment { get; set; }
    }
}
