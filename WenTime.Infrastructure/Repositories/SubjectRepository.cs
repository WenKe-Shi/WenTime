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
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;

        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Subject model)
        {
            await _context.Subjects.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public void Delete(Subject model)
        {
            model.IsDeleted = true;
            model.Updated = DateTime.Now;
            Update(model);
        }

        public async Task<IEnumerable<Subject>> GetAllAsync()
        {
            return await _context.Subjects.Where(t => !t.IsDeleted).AsNoTracking().ToListAsync();
        }

        //public async Task<IEnumerable<Subject>> GetAllByUserIdAsync(int userId)
        //{
        //    return await _context.Subjects
        //        .Where(s => (!s.UserId.HasValue || s.UserId.Value == userId) && !s.IsDeleted)
        //        .AsNoTracking()
        //        .ToListAsync();
        //}

        public async Task<Subject> GetByIdAsync(int id)
        {
            return await _context.Subjects.FindAsync(id);
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public void Update(Subject model)
        {
            model.Updated = DateTime.Now;
            _context.Subjects.Update(model);
        }

        public async Task<List<Subject>> GetSubjectsByIdsAsync(List<int> ids)
        {
            return await _context.Subjects
                .Where(s => ids.Contains(s.Id) && !s.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Subject> GetByNameAsync(string name)
        {
            return await _context.Subjects
                .Where(s => s.Name == name && !s.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Subject>> GetAllByUserIdAsync(int userId)
        {
            return await _context.User2Subjects
                .Where(us => us.UserId == userId)
                .Include(us => us.Subject)
                .Where(us => !us.Subject.IsDeleted)
                .Select(us => us.Subject)
                .ToListAsync();
        }

    }
}
