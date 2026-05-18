using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    public interface IStudyRecordRepository
    {
        Task<StudyRecord> GetByIdAsync(int id);
        Task<IEnumerable<StudyRecord>> GetAllAsync();
        Task<(StudyRecord record, bool isNewCheckin)> AddAsync(StudyRecord model);
        void Update(StudyRecord model);
        void Delete(StudyRecord model);
        Task<int> SaveChangesAsync();
        Task<IEnumerable<StudyRecord>> SelectAllByUserIdAsync(int userId);
        Task<IEnumerable<StudyRecord>> SelectAllByUserIdAndSubjectIdAsync(int userId, int subjectId);
        
        // 新增的统计方法
        Task<IEnumerable<StudyRecord>> GetWeeklyRecordsAsync(int userId, DateTime weekStart, DateTime weekEnd);
        Task<IEnumerable<StudyRecord>> GetMonthlyRecordsAsync(int userId, int year, int month);
        Task<IEnumerable<StudyRecord>> GetYearlyRecordsAsync(int userId, int year);
        Task<int> GetCurrentStreakDaysAsync(int userId, DateTime currentDate);
        Task<Dictionary<DayOfWeek, int>> GetDailyStudyMinutesAsync(int userId, DateTime startDate, DateTime endDate);
        Task<int> GetMaxDailyStudyMinutesAsync(int userId);
        
        // 用户总体统计方法
        Task<int> GetTotalStudyMinutesAsync(int userId);
        Task<int> GetTotalStudyDaysAsync(int userId);
        Task<int> GetMaxStreakDaysAsync(int userId);
        Task<DateTime?> GetFirstStudyDateAsync(int userId);
        Task<DateTime?> GetLastStudyDateAsync(int userId);
        
        // 获取指定日期范围内的学习记录
        Task<IEnumerable<StudyRecord>> GetRecordsByDateRangeAsync(int userId, DateTime startDate, DateTime endDate);

        //番茄钟统计方法
        Task<int> GetTotalTomotoStreaksAsync(int userId, DateTime? date);
    }
}
