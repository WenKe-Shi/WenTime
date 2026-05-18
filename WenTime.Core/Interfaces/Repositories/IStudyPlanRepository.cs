using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Core.Interfaces
{
    public interface IStudyPlanRepository : IBaseRepository<StudyPlan>
    {
        Task<bool> HasOverlappingPlansAsync(StudyPlan plan);
        Task<List<StudyPlan>> GetTodayPlanAsync(int userId, DateTime date);
        Task<StudyPlan> GetTodayPlanBySubjectAsync(int userId, int subjectId, DateTime date);
        Task<List<StudyPlan>> GetTodayPlansForAllSubjectsAsync(int userId, DateTime date);
        Task<List<StudyPlan>> GetWeeklyPlanAsync(int userId, DateTime weekStart, DateTime weekEnd);
        Task<List<StudyPlan>> GetWeeklyPlanBySubjectAsync(int userId, int subjectId, DateTime weekStart, DateTime weekEnd);
        Task<List<StudyPlan>> GetAllActivePlansAsync(int userId);
        Task<List<StudyPlan>> GetDefaultPlansAsync(int userId);
        
        /// <summary>
        /// 更新计划活跃状态，将过期的计划设置为非活跃
        /// </summary>
        /// <returns>更新的计划数量</returns>
        Task<int> UpdatePlansActiveStatusAsync();
        
        /// <summary>
        /// 获取指定科目的所有学习计划
        /// </summary>
        /// <param name="subjectId">科目ID</param>
        /// <returns>学习计划列表</returns>
        Task<List<StudyPlan>> GetBySubjectIdAsync(int subjectId);
    }
}
