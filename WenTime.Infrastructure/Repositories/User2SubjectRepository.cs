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
    public class User2SubjectRepository : IUser2SubjectRepository
    {
        private readonly AppDbContext _context;

        public User2SubjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User2Subject user2Subject)
        {
            await _context.User2Subjects.AddAsync(user2Subject);
        }

        public void Delete(User2Subject user2Subject)
        {
            _context.User2Subjects.Update(user2Subject);
        }

        public async Task<IEnumerable<User2Subject>> GetByUserIdAsync(int userId)
        {
            return await _context.User2Subjects
                .Where(us => us.UserId == userId)
                .Include(us => us.Subject)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User2Subject> GetByUserIdAndSubjectIdAsync(int userId, int subjectId)
        {
            return await _context.User2Subjects
                .Where(us => us.UserId == userId && us.SubjectId == subjectId)
                .FirstOrDefaultAsync();
        }

        public void Update(User2Subject user2Subject)
        {
            _context.User2Subjects.Update(user2Subject);
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public async Task<User2Subject> GetByIdAsync(int id)
        {
            return await _context.Set<User2Subject>().FindAsync(id);
        }

        public async Task<IEnumerable<User2Subject>> GetAllAsync()
        {
            return await _context.Set<User2Subject>().AsNoTracking()
                .ToListAsync();
        }
    }
} 