using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    public interface ISubjectRepository
    {
        Task<Subject> GetByIdAsync(int id);
        Task<IEnumerable<Subject>> GetAllAsync();
        Task<IEnumerable<Subject>> GetAllByUserIdAsync(int userId);
        Task AddAsync(Subject model);
        void Update(Subject model);
        void Delete(Subject model);
        Task<int> SaveChangesAsync();
        Task<List<Subject>> GetSubjectsByIdsAsync(List<int> ids);
        
        /// <summary>
        /// 根据科目名称查找科目
        /// </summary>
        Task<Subject> GetByNameAsync(string name);
        
        ///// <summary>
        ///// 通过用户关联获取科目列表
        ///// </summary>
        //Task<IEnumerable<Subject>> GetSubjectsByUserRelationAsync(int userId);
    }
}
