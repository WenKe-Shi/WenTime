using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Repositories
{
    public class StudyPlanRepository : BaseRepository<StudyPlan>, IStudyPlanRepository
    {
        private readonly AppDbContext _context;

        public StudyPlanRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        /// <summary>
        /// 更新计划活跃状态，将过期的计划设置为非活跃
        /// </summary>
        /// <returns>更新的计划数量</returns>
        public async Task<int> UpdatePlansActiveStatusAsync()
        {
            var today = DateTime.Today;
            
            // 查找所有已过期但仍标记为活跃的计划
            var expiredPlans = await _context.Set<StudyPlan>()
                .Where(p => p.IsActive && !p.IsDefault && p.EndDate.Date < today && !p.IsDeleted)
                .ToListAsync();

            if (!expiredPlans.Any())
            {
                return 0;
            }

            // 更新过期计划的活跃状态
            foreach (var plan in expiredPlans)
            {
                plan.IsActive = false;
            }

            return await _context.SaveChangesAsync();
        }

        // 检查单个计划是否活跃
        private bool CheckPlanIsActive(StudyPlan plan)
        {
            if (plan.IsDefault) // 默认计划始终活跃
                return true;
                
            return plan.EndDate.Date >= DateTime.Today;
        }

        public async Task<bool> HasOverlappingPlansAsync(StudyPlan plan)
        {
            // 检查是否有时间重叠的计划 (同一用户同一科目)
            return await _context.Set<StudyPlan>()
                .AnyAsync(p => 
                    p.Id != plan.Id && // 排除更新自身
                    p.UserId == plan.UserId && 
                    p.SubjectId == plan.SubjectId &&
                    p.IsActive &&
                    !p.IsDefault && // 默认计划不参与重叠检查
                    ((p.StartDate <= plan.StartDate && p.EndDate >= plan.StartDate) || // 开始日期在现有计划范围内
                    (p.StartDate <= plan.EndDate && p.EndDate >= plan.EndDate) || // 结束日期在现有计划范围内
                    (plan.StartDate <= p.StartDate && plan.EndDate >= p.EndDate)) &&
                    !p.IsDeleted); // 完全包含现有计划
        }

        public async Task<List<StudyPlan>> GetTodayPlanAsync(int userId, DateTime date)
        {
            // 获取所有科目在指定日期的计划
            return await GetTodayPlansForAllSubjectsAsync(userId, date);
        }

        // 获取所有科目的当天计划，每个科目返回优先级最高的计划
        public async Task<List<StudyPlan>> GetTodayPlansForAllSubjectsAsync(int userId, DateTime date)
        {
            // 获取用户所有科目
            var subjects = await _context.Subjects
                .Where(s => (!s.UserId.HasValue || s.UserId.Value == userId) && !s.IsDeleted)
                .Select(s => s.Id)
                .ToListAsync();

            var result = new List<StudyPlan>();
            
            // 为每个科目获取优先级最高的计划
            foreach (var subjectId in subjects)
            {
                var plan = await GetTodayPlanBySubjectAsync(userId, subjectId, date);
                if (plan != null)
                {
                    result.Add(plan);
                }
            }
            
            return result;
        }

        // 根据科目获取计划
        public async Task<StudyPlan> GetTodayPlanBySubjectAsync(int userId, int subjectId, DateTime date)
        {
            // 首先检查日期范围内的活跃计划
            var plan = await _context.Set<StudyPlan>()
                .Include(p => p.Subject)  // 添加Include以加载科目信息
                .Where(p => 
                    p.UserId == userId && 
                    p.SubjectId == subjectId && 
                    p.IsActive && 
                    !p.IsDefault && 
                    p.StartDate.Date <= date.Date && 
                    p.EndDate.Date >= date.Date &&
                    !p.IsDeleted)
                .OrderByDescending(p => p.Priority)
                .FirstOrDefaultAsync();

            // 检查查询到的计划是否已过期（但仍标记为活跃）
            if (plan != null && !CheckPlanIsActive(plan))
            {
                plan.IsActive = false;
                await _context.SaveChangesAsync();
                return null; // 计划已过期，返回null
            }

            // 如果没有找到，则返回该科目的默认计划
            if (plan == null)
            {
                plan = await _context.Set<StudyPlan>()
                    .Include(p => p.Subject)  // 添加Include以加载科目信息
                    .Where(p => 
                        p.UserId == userId && 
                        p.SubjectId == subjectId && 
                        p.IsActive && 
                        p.IsDefault &&
                        !p.IsDeleted)
                    .OrderByDescending(p => p.Priority)
                    .FirstOrDefaultAsync();
            }

            return plan;
        }

        public async Task<List<StudyPlan>> GetWeeklyPlanAsync(int userId, DateTime weekStart, DateTime weekEnd)
        {
            // 获取周内各天的所有科目计划
            var result = new List<StudyPlan>();
            
            // 获取用户所有科目
            var subjects = await _context.User2Subjects
                .Where(s => (s.UserId == userId))
                .Select(s => new { Id = s.SubjectId })
                .ToListAsync();
            
            // 获取周内每天每个科目的计划
            for (var day = weekStart; day <= weekEnd; day = day.AddDays(1))
            {
                foreach (var subject in subjects)
                {
                    var plan = await GetTodayPlanBySubjectAsync(userId, subject.Id, day);
                    if (plan != null && !result.Any(p => p.Id == plan.Id))
                    {
                        result.Add(plan);
                    }
                }
            }
            
            return result;
        }

        public async Task<List<StudyPlan>> GetWeeklyPlanBySubjectAsync(int userId, int subjectId, DateTime weekStart, DateTime weekEnd)
        {
            // 获取特定科目在周内所有日期的计划
            var activePlans = await _context.Set<StudyPlan>()
                .Where(p => 
                    p.UserId == userId && 
                    p.SubjectId == subjectId && 
                    p.IsActive && 
                    !p.IsDefault && 
                    ((p.StartDate.Date <= weekEnd.Date && p.EndDate.Date >= weekStart.Date)) &&
                    !p.IsDeleted)
                .OrderByDescending(p => p.Priority)
                .ToListAsync();

            // 如果没有活跃计划，尝试获取默认计划
            if (!activePlans.Any())
            {
                var defaultPlan = await _context.Set<StudyPlan>()
                    .Where(p => 
                        p.UserId == userId && 
                        p.SubjectId == subjectId && 
                        p.IsActive && 
                        p.IsDefault &&
                        !p.IsDeleted)
                    .OrderByDescending(p => p.Priority)
                    .FirstOrDefaultAsync();

                if (defaultPlan != null)
                {
                    activePlans.Add(defaultPlan);
                }
            }

            return activePlans;
        }

        public async Task<List<StudyPlan>> GetAllActivePlansAsync(int userId)
        {
            return await _context.Set<StudyPlan>()
                .Include(p => p.Subject)
                .Where(p => p.UserId == userId && p.IsActive && !p.IsDeleted)
                .OrderBy(p => p.Subject.Name)
                .ThenByDescending(p => p.Priority)
                .ToListAsync();
        }

        public async Task<List<StudyPlan>> GetDefaultPlansAsync(int userId)
        {
            return await _context.Set<StudyPlan>()
                .Include(p => p.Subject)
                .Where(p => p.UserId == userId && p.IsActive && p.IsDefault && !p.IsDeleted)
                .OrderBy(p => p.Subject.Name)
                .ToListAsync();
        }

        /// <summary>
        /// 获取指定科目的所有学习计划
        /// </summary>
        /// <param name="subjectId">科目ID</param>
        /// <returns>学习计划列表</returns>
        public async Task<List<StudyPlan>> GetBySubjectIdAsync(int subjectId)
        {
            return await _context.Set<StudyPlan>()
                .Where(p => p.SubjectId == subjectId && !p.IsDeleted)
                .ToListAsync();
        }
    }
}
