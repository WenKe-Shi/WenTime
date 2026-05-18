using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Models
{
    /// <summary>
    /// 科目表
    /// </summary>
    public class Subject:BaseEntity
    {
        public string Name {  get; set; }
        public string Code {  get; set; }
        public int? UserId {  get; set; }
    }
}
