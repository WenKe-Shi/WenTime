using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core.Interfaces
{
    public interface IBaseRepository<T>
        where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T model);
        void Update(T model);
        void Delete(T model);
        Task<int> SaveChangesAsync();
    }
}
