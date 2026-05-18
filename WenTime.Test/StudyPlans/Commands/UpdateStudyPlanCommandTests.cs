using AutoMapper;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyPlans.Commands;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Test.StudyPlans.Commands
{
    public class UpdateStudyPlanCommandTests
    {
        private readonly Mock<IStudyPlanRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        
        public UpdateStudyPlanCommandTests()
        {
            _mockRepository = new Mock<IStudyPlanRepository>();
            _mockMapper = new Mock<IMapper>();
        }
        
        [Fact]
        public async Task Handle_ShouldUpdateStudyPlan_WhenNoOverlappingPlans()
        {
            // Arrange
            var existingPlan = new StudyPlan
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            var command = new UpdateStudyPlanCommand
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 2, // 修改科目
                DailyGoalMinutes = 90, // 修改时长
                StartDate = new DateTime(2025, 2, 1), // 修改开始日期
                EndDate = new DateTime(2025, 2, 28), // 修改结束日期
                TimeZone = "UTC+8",
                Priority = 2, // 修改优先级
                IsActive = true,
                IsDefault = false
            };
            
            _mockRepository.Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync(existingPlan);
                
            _mockRepository.Setup(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()))
                .ReturnsAsync(false);
                
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(1);
                
            var expectedResult = new StudyPlanBean
            {
                Id = command.Id,
                UserId = command.UserId,
                SubjectId = command.SubjectId,
                DailyGoalMinutes = command.DailyGoalMinutes,
                StartDate = command.StartDate,
                EndDate = command.EndDate
            };
            
            _mockMapper.Setup(m => m.Map<StudyPlanBean>(It.IsAny<StudyPlan>()))
                .Returns(expectedResult);
                
            var handler = new UpdateStudyPlanCommandHandler(_mockRepository.Object, _mockMapper.Object);
            
            // Act
            var result = await handler.Handle(command, CancellationToken.None);
            
            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Id, result.Id);
            Assert.Equal(command.SubjectId, result.SubjectId);
            Assert.Equal(command.DailyGoalMinutes, result.DailyGoalMinutes);
            Assert.Equal(command.StartDate, result.StartDate);
            Assert.Equal(command.EndDate, result.EndDate);
            
            _mockRepository.Verify(r => r.Update(It.Is<StudyPlan>(p => 
                p.Id == command.Id && 
                p.SubjectId == command.SubjectId &&
                p.DailyGoalMinutes == command.DailyGoalMinutes &&
                p.StartDate == command.StartDate &&
                p.EndDate == command.EndDate)), 
                Times.Once);
                
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        
        [Fact]
        public async Task Handle_ShouldThrowException_WhenPlanNotFound()
        {
            // Arrange
            var command = new UpdateStudyPlanCommand
            {
                Id = 999, // 不存在的ID
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            _mockRepository.Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync((StudyPlan)null); // 返回null表示计划不存在
                
            var handler = new UpdateStudyPlanCommandHandler(_mockRepository.Object, _mockMapper.Object);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(command, CancellationToken.None));
                
            Assert.Contains("找不到指定的学习计划", exception.Message);
            
            _mockRepository.Verify(r => r.Update(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        
        [Fact]
        public async Task Handle_ShouldThrowException_WhenUserIdDoesNotMatch()
        {
            // Arrange
            var existingPlan = new StudyPlan
            {
                Id = 1,
                UserId = 1001, // 原计划的用户ID
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            var command = new UpdateStudyPlanCommand
            {
                Id = 1,
                UserId = 1002, // 不匹配的用户ID
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            _mockRepository.Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync(existingPlan);
                
            var handler = new UpdateStudyPlanCommandHandler(_mockRepository.Object, _mockMapper.Object);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(command, CancellationToken.None));
                
            Assert.Contains("无法修改其他用户的学习计划", exception.Message);
            
            _mockRepository.Verify(r => r.Update(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        
        [Fact]
        public async Task Handle_ShouldThrowException_WhenPlansOverlap()
        {
            // Arrange
            var existingPlan = new StudyPlan
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            var command = new UpdateStudyPlanCommand
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 2, 1),
                EndDate = new DateTime(2025, 2, 28),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = false
            };
            
            _mockRepository.Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync(existingPlan);
                
            _mockRepository.Setup(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()))
                .ReturnsAsync(true); // 有重叠的计划
                
            var handler = new UpdateStudyPlanCommandHandler(_mockRepository.Object, _mockMapper.Object);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(command, CancellationToken.None));
                
            Assert.Contains("计划时间与现有计划重叠", exception.Message);
            
            _mockRepository.Verify(r => r.Update(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        
        [Fact]
        public async Task Handle_ShouldNotCheckOverlap_WhenDefaultPlan()
        {
            // Arrange
            var existingPlan = new StudyPlan
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 60,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = true // 默认计划
            };
            
            var command = new UpdateStudyPlanCommand
            {
                Id = 1,
                UserId = 1001,
                SubjectId = 1,
                DailyGoalMinutes = 90, // 修改时长
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                TimeZone = "UTC+8",
                Priority = 1,
                IsActive = true,
                IsDefault = true // 仍然是默认计划
            };
            
            _mockRepository.Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync(existingPlan);
                
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(1);
                
            var expectedResult = new StudyPlanBean
            {
                Id = command.Id,
                UserId = command.UserId,
                SubjectId = command.SubjectId,
                DailyGoalMinutes = command.DailyGoalMinutes,
                IsDefault = true
            };
            
            _mockMapper.Setup(m => m.Map<StudyPlanBean>(It.IsAny<StudyPlan>()))
                .Returns(expectedResult);
                
            var handler = new UpdateStudyPlanCommandHandler(_mockRepository.Object, _mockMapper.Object);
            
            // Act
            var result = await handler.Handle(command, CancellationToken.None);
            
            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.DailyGoalMinutes, result.DailyGoalMinutes);
            Assert.True(result.IsDefault);
            
            // 确认没有检查重叠
            _mockRepository.Verify(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.Update(It.IsAny<StudyPlan>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
} 