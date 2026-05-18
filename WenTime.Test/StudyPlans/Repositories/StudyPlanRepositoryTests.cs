using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;
using WenTime.Infrastructure;
using WenTime.Infrastructure.Repositories;

namespace WenTime.Test.StudyPlans.Repositories
{
    public class StudyPlanRepositoryTests
    {
        private readonly IStudyPlanRepository _repository;
        private readonly AppDbContext _context;

        public StudyPlanRepositoryTests(AppDbContext context)
        {
            _context = context;
            _repository = new StudyPlanRepository(context);
        }

        // 测试检查计划重叠
        [Fact]
        public async Task HasOverlappingPlansAsync_ShouldReturnTrue_WhenPlansOverlap()
        {
            // Arrange
            var userId = 1001;
            var subjectId = 1;
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
            
            // 首先添加一个计划
            var existingPlan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            await _context.Set<StudyPlan>().AddAsync(existingPlan);
            await _context.SaveChangesAsync();
            
            // 创建一个重叠的计划
            var overlapPlan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 30,
                StartDate = new DateTime(2025, 1, 15),
                EndDate = new DateTime(2025, 2, 15),
                TimeZone = "UTC+8",
                Priority = 2,
                IsActive = true,
                IsDefault = false
            };
            
            // Act
            var hasOverlap = await _repository.HasOverlappingPlansAsync(overlapPlan);
            
            // Assert
            Assert.True(hasOverlap);
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
        }
        
        [Fact]
        public async Task HasOverlappingPlansAsync_ShouldReturnFalse_WhenPlansDoNotOverlap()
        {
            // Arrange
            var userId = 1001;
            var subjectId = 1;
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
            
            // 首先添加一个计划
            var existingPlan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            await _context.Set<StudyPlan>().AddAsync(existingPlan);
            await _context.SaveChangesAsync();
            
            // 创建一个非重叠的计划
            var nonOverlapPlan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 30,
                StartDate = new DateTime(2025, 2, 1),
                EndDate = new DateTime(2025, 2, 28),
                TimeZone = "UTC+8",
                Priority = 2,
                IsActive = true,
                IsDefault = false
            };
            
            // Act
            var hasOverlap = await _repository.HasOverlappingPlansAsync(nonOverlapPlan);
            
            // Assert
            Assert.False(hasOverlap);
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
        }
        
        [Fact]
        public async Task GetTodayPlanAsync_ShouldReturnCorrectPlan_WhenDateIsInRange()
        {
            // Arrange
            var userId = 1001;
            var subjectId = 1;
            var today = new DateTime(2025, 3, 15);
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
            
            // 添加一个包含今天的计划
            var plan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 3, 1),
                EndDate = new DateTime(2025, 3, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            await _context.Set<StudyPlan>().AddAsync(plan);
            await _context.SaveChangesAsync();
            
            // Act
            var result = await _repository.GetTodayPlanAsync(userId, today);
            
            // Assert
            Assert.NotNull(result);
            Assert.True(result.Any(t => t.Id == plan.Id));

            // 清理测试数据
            await CleanTestDataAsync(userId);
        }
        
        [Fact]
        public async Task GetTodayPlanAsync_ShouldReturnDefaultPlan_WhenNoActivePlanExists()
        {
            // Arrange
            var userId = 1001;
            var subjectId = 1;
            var today = new DateTime(2025, 5, 15); // 没有计划覆盖这个日期
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
            
            // 添加一个默认计划
            var defaultPlan = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId,
                DailyGoalMinutes = 30,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = true
            };
            
            await _context.Set<StudyPlan>().AddAsync(defaultPlan);
            await _context.SaveChangesAsync();
            
            // Act
            var result = await _repository.GetTodayPlanAsync(userId, today);
            
            // Assert
            Assert.NotNull(result);
            Assert.True(result.Any(t=>t.Id == defaultPlan.Id));
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
        }
        
        [Fact]
        public async Task GetWeeklyPlanAsync_ShouldReturnAllPlansInWeek()
        {
            // Arrange
            var userId = 1001;
            var subjectId1 = 1;
            var subjectId2 = 2;
            var weekStart = new DateTime(2025, 4, 1);
            var weekEnd = new DateTime(2025, 4, 7);
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
            
            // 添加两个不同科目的计划，都在本周内
            var plan1 = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 3, 15),
                EndDate = new DateTime(2025, 4, 15),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            var plan2 = new StudyPlan
            {
                UserId = userId,
                SubjectId = subjectId2,
                DailyGoalMinutes = 45,
                StartDate = new DateTime(2025, 4, 1),
                EndDate = new DateTime(2025, 4, 30),
                TimeZone = "UTC+8",
                Priority = 2,
                IsActive = true,
                IsDefault = false
            };
            
            await _context.Set<StudyPlan>().AddRangeAsync(plan1, plan2);
            await _context.SaveChangesAsync();
            
            // Act
            var results = await _repository.GetWeeklyPlanAsync(userId, weekStart, weekEnd);
            
            // Assert
            Assert.NotNull(results);
            Assert.Equal(2, results.Count);
            
            // 清理测试数据
            await CleanTestDataAsync(userId);
        }
        
        // 帮助方法：清理测试数据
        private async Task CleanTestDataAsync(int userId)
        {
            var plansToDelete = await _context.Set<StudyPlan>()
                .Where(p => p.UserId == userId)
                .ToListAsync();
                
            if (plansToDelete.Any())
            {
                _context.Set<StudyPlan>().RemoveRange(plansToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
} 