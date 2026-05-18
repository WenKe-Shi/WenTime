using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 用户表
    /// </summary>
    public class User:BaseEntity
    {
        public Guid UserId { get; set; }
        public string UserName {  get; set; }
        public string? TargetSchool { get; set; }
        public string? TargetMajor { get; set; }
        public string? Phone {  get; set; }
        public string OpenId {  get; set; }
        public string? AvatarUrl { get; set; }
        public string? Gender { get; set; }
        
        /// <summary>
        /// 用户类型：SuperAdmin, Admin, User
        /// </summary>
        public string UserType { get; set; } = "User";
        
        /// <summary>
        /// 用户状态
        /// </summary>
        public string Status { get; set; } = "Active";
        
        /// <summary>
        /// 考试时间
        /// </summary>
        public DateTime? ExamDate {  get; set; }
        /// <summary>
        /// 每日打卡目标
        /// </summary>
        public int? DailyStudyGoal {  get; set; }
        /// <summary>
        /// 最后打卡时间
        /// </summary>
        public DateTime? LastCheckinDate { get; set; }
        /// <summary>
        /// 连续打卡天数
        /// </summary>
        public int? CurrentContinuousDays {  get; set; }
        /// <summary>
        /// 最大连续打卡天数
        /// </summary>
        public int? MaxContinuousDays {  get; set; }
    }
}
