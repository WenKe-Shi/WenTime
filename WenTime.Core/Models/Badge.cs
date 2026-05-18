using System;
using System.ComponentModel.DataAnnotations;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 成就徽章实体
    /// </summary>
    public class Badge : BaseEntity
    {
        /// <summary>
        /// 徽章ID
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        
        /// <summary>
        /// 徽章描述
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string Description { get; set; }
        
        /// <summary>
        /// 图标URL
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string IconUrl { get; set; }
        
        /// <summary>
        /// 条件类型
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string ConditionType { get; set; }
        
        /// <summary>
        /// 条件值
        /// </summary>
        [Required]
        public int ConditionValue { get; set; }
        
        /// <summary>
        /// 科目代码（可空）
        /// </summary>
        [MaxLength(20)]
        public string? SubjectCode { get; set; }
        
        /// <summary>
        /// 等级（可空）
        /// </summary>
        public int? Level { get; set; }
    }
} 