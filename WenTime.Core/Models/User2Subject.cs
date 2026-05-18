using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 用户与科目关联表
    /// </summary>
    public class User2Subject
    {
        public int Id { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 科目ID
        /// </summary>
        public int SubjectId { get; set; }
        
        /// <summary>
        /// 用户实体导航属性
        /// </summary>
        public User User { get; set; }
        
        /// <summary>
        /// 科目实体导航属性
        /// </summary>
        public Subject Subject { get; set; }
    }
} 