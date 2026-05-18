using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 用户成就实体
    /// </summary>
    public class UserBadge : BaseEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserID { get; set; }
        
        /// <summary>
        /// 徽章ID
        /// </summary>
        [Required]
        public int BadgeID { get; set; }
        
        /// <summary>
        /// 当前进度
        /// </summary>
        [Required]
        public int CurrentProgress { get; set; }
        
        /// <summary>
        /// 获得日期（为空表示未获得）
        /// </summary>
        public DateTime? AcquiredDate { get; set; }
        
        // 导航属性
        [ForeignKey("UserID")]
        public virtual User User { get; set; }
        
        [ForeignKey("BadgeID")]
        public virtual Badge Badge { get; set; }
    }
} 