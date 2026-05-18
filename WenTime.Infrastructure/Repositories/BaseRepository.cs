using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T>
        where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task AddAsync(T model)
        {
            // 设置创建时间
            if (model.Created == null)
            {
                model.Created = DateTime.Now;
            }
            model.IsDeleted = false;
            model.Updated = DateTime.Now;
            
            await _dbSet.AddAsync(model);
        }

        public virtual void Delete(T model)
        {
            // 逻辑删除
            model.IsDeleted = true;
            model.Updated = DateTime.Now;
            _dbSet.Update(model);
            
            // 如果需要物理删除，使用下面的代码
            // _dbSet.Remove(model);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet
                .Where(entity => !entity.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public virtual void Update(T model)
        {
            // 设置更新时间
            model.Updated = DateTime.Now;
            
            // 如果实体已被跟踪，只需更新状态
            var entry = _context.Entry(model);
            if (entry.State == EntityState.Detached)
            {
                _dbSet.Attach(model);
            }
            
            entry.State = EntityState.Modified;
        }
    }
}
