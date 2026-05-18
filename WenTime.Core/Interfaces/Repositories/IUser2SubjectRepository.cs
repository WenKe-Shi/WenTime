using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    public interface IUser2SubjectRepository : IBaseRepository<User2Subject>
    {
        /// <summary>
        /// 获取用户的所有科目关联
        /// </summary>
        Task<IEnumerable<User2Subject>> GetByUserIdAsync(int userId);
        
        /// <summary>
        /// 根据用户ID和科目ID获取关联
        /// </summary>
        Task<User2Subject> GetByUserIdAndSubjectIdAsync(int userId, int subjectId);
    }
} 