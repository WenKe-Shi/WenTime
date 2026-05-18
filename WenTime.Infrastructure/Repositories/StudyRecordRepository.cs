using Microsoft.AspNetCore.Http.HttpResults;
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
    public class StudyRecordRepository : IStudyRecordRepository
    {
        private readonly AppDbContext _appDbContext;
        
        public StudyRecordRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        
        public async Task<(StudyRecord record, bool isNewCheckin)> AddAsync(StudyRecord model)
        {
            //保存打卡信息
            await _appDbContext.AddAsync(model);
            await _appDbContext.SaveChangesAsync();
            return (model, true);
        }

        public void Delete(StudyRecord model)
        {
            _appDbContext.StudyRecords.Remove(model);
        }

        public async Task<IEnumerable<StudyRecord>> GetAllAsync()
        {
            return await _appDbContext.StudyRecords.Where(t => !t.IsDeleted).AsNoTracking().ToListAsync();
        }

        public async Task<StudyRecord> GetByIdAsync(int id)
        {
            return await _appDbContext.StudyRecords.FindAsync(id);
        }

        public async Task<IEnumerable<StudyRecord>> SelectAllByUserIdAsync(int userId)
        {
            return await _appDbContext.StudyRecords.Where(t => t.UserId == userId && !t.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<StudyRecord>> SelectAllByUserIdAndSubjectIdAsync(int userId, int subjectId)
        {
            return await _appDbContext.StudyRecords.Where(t => t.UserId == userId && t.SubjectId == subjectId && !t.IsDeleted).ToListAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }

        public void Update(StudyRecord model)
        {
            _appDbContext.StudyRecords.Update(model);
        }

        public async Task<IEnumerable<StudyRecord>> GetWeeklyRecordsAsync(int userId, DateTime weekStart, DateTime weekEnd)
        {
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && r.StudyDate.Value.Date >= weekStart.Date && r.StudyDate.Value.Date <= weekEnd.Date && !r.IsDeleted)
                .OrderBy(r => r.StudyDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StudyRecord>> GetMonthlyRecordsAsync(int userId, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && r.StudyDate.Value.Date >= startDate.Date && r.StudyDate.Value.Date <= endDate.Date && !r.IsDeleted)
                .OrderBy(r => r.StudyDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StudyRecord>> GetYearlyRecordsAsync(int userId, int year)
        {
            var startDate = new DateTime(year, 1, 1);
            var endDate = new DateTime(year, 12, 31);
            
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && r.StudyDate.Value.Date >= startDate.Date && r.StudyDate.Value.Date <= endDate.Date && !r.IsDeleted)
                .OrderBy(r => r.StudyDate)
                .ToListAsync();
        }

        public async Task<int> GetCurrentStreakDaysAsync(int userId, DateTime currentDate)
        {
            // 获取用户所有的学习记录，按日期降序排序
            var allRecords = await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .OrderByDescending(r => r.StudyDate.Value.Date)
                .ToListAsync();
            
            // 按日期分组，确保每天只统计一次
            var dailyRecords = allRecords
                .GroupBy(r => r.StudyDate.Value.Date)
                .Select(g => g.Key)
                .OrderByDescending(date => date)
                .ToList();
            
            if (!dailyRecords.Any())
            {
                return 0;
            }
            
            // 从最近的记录开始往前检查，确定连续的天数
            int streakDays = 1; // 至少有一条记录，所以从1开始
            var checkDate = dailyRecords.First();
            
            // 检查是否包含今天或昨天的记录，如果没有，则连续打卡已中断
            if (checkDate.Date != currentDate.Date && checkDate.Date != currentDate.AddDays(-1).Date)
            {
                return 0;
            }
            
            // 如果最后一条记录是昨天的，则从昨天开始，否则从今天开始
            var startDate = checkDate;
            
            for (int i = 1; i < dailyRecords.Count; i++)
            {
                // 预期的日期应该是前一天
                var expectedDate = startDate.AddDays(-i);
                
                if (dailyRecords[i].Date == expectedDate.Date)
                {
                    streakDays++;
                }
                else
                {
                    // 连续记录中断
                    break;
                }
            }
            
            return streakDays;
        }

        public async Task<Dictionary<DayOfWeek, int>> GetDailyStudyMinutesAsync(int userId, DateTime startDate, DateTime endDate)
        {
            var records = await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && r.StudyDate.Value.Date >= startDate.Date && r.StudyDate.Value.Date <= endDate.Date && !r.IsDeleted)
                .ToListAsync();
            
            // 按星期几分组统计总分钟数
            var result = records
                .GroupBy(r => r.StudyDate.Value.DayOfWeek)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => r.StudyMinutes)
                );
            
            // 确保所有星期几都有值
            foreach (DayOfWeek dayOfWeek in Enum.GetValues(typeof(DayOfWeek)))
            {
                if (!result.ContainsKey(dayOfWeek))
                {
                    result[dayOfWeek] = 0;
                }
            }
            
            return result;
        }
        
        public async Task<int> GetMaxDailyStudyMinutesAsync(int userId)
        {
            // 获取所有日期的学习记录
            var records = await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .ToListAsync();
                
            if (!records.Any())
            {
                return 0;
            }
            
            // 按日期分组，然后找出单日学习时间最长的
            var maxDailyMinutes = records
                .GroupBy(r => r.StudyDate.Value.Date)
                .Max(g => g.Sum(r => r.StudyMinutes));
                
            return maxDailyMinutes;
        }
        
        public async Task<int> GetTotalStudyMinutesAsync(int userId)
        {
            // 获取用户所有学习记录的总分钟数
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && !r.IsDeleted)
                .SumAsync(r => r.StudyMinutes);
        }
        
        public async Task<int> GetTotalStudyDaysAsync(int userId)
        {
            // 获取用户有学习记录的总天数（每天只计算一次）
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .Select(r => r.StudyDate.Value.Date)
                .Distinct()
                .CountAsync();
        }
        public async Task<int> GetTotalTomotoStreaksAsync(int userId, DateTime? date)
        {
            // 获取用户番茄钟打卡总次数
            if (date.HasValue)
            {
                return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && r.StudyDate.Value.Date == date.Value.Date && !r.IsDeleted && r.IsTomatoClock)
                .Distinct()
                .CountAsync();
            }
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted && r.IsTomatoClock)
                .Distinct()
                .CountAsync();
        }

        public async Task<int> GetMaxStreakDaysAsync(int userId)
        {
            // 首先检查用户表中是否已有记录
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user != null && user.MaxContinuousDays.HasValue)
            {
                return user.MaxContinuousDays.Value;
            }
            
            // 如果用户表没有记录，则从打卡记录中计算
            var allRecords = await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .Select(r => r.StudyDate.Value.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();
                
            if (!allRecords.Any())
            {
                return 0;
            }
            
            int currentStreak = 1;
            int maxStreak = 1;
            
            for (int i = 1; i < allRecords.Count; i++)
            {
                if (allRecords[i] == allRecords[i - 1].AddDays(1))
                {
                    // 连续天数
                    currentStreak++;
                    maxStreak = Math.Max(maxStreak, currentStreak);
                }
                else
                {
                    // 连续中断
                    currentStreak = 1;
                }
            }
            
            return maxStreak;
        }
        
        public async Task<DateTime?> GetFirstStudyDateAsync(int userId)
        {
            // 获取用户首次打卡日期
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .OrderBy(r => r.StudyDate.Value)
                .Select(r => r.StudyDate.Value.Date)
                .FirstOrDefaultAsync();
        }
        
        public async Task<DateTime?> GetLastStudyDateAsync(int userId)
        {
            // 获取最后一条记录的日期
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId && r.StudyDate.HasValue && !r.IsDeleted)
                .OrderByDescending(r => r.StudyDate.Value)
                .Select(r => (DateTime?)r.StudyDate.Value)
                .FirstOrDefaultAsync();
        }
        
        public async Task<IEnumerable<StudyRecord>> GetRecordsByDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
        {
            return await _appDbContext.StudyRecords
                .Where(r => r.UserId == userId 
                    && r.StudyDate.HasValue 
                    && r.StudyDate.Value.Date >= startDate.Date 
                    && r.StudyDate.Value.Date <= endDate.Date
                    && !r.IsDeleted)
                .Include(r => r.Subject)
                .OrderBy(r => r.StudyDate)
                .ToListAsync();
        }
    }
}
