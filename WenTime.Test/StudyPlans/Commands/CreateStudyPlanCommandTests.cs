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
    public class CreateStudyPlanCommandTests
    {
        private readonly Mock<IStudyPlanRepository> _mockRepository;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IMapper> _mockMapper;
        
        public CreateStudyPlanCommandTests()
        {
            _mockRepository = new Mock<IStudyPlanRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
        }
        
        [Fact]
        public async Task Handle_ShouldCreateStudyPlan_WhenNoOverlappingPlans()
        {
            // Arrange
            var command = new CreateStudyPlanCommand
            {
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
            
            _mockRepository.Setup(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()))
                .ReturnsAsync(false);
                
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<StudyPlan>()))
                .Returns(Task.CompletedTask);
                
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(1);
                
            var expectedResult = new StudyPlanBean
            {
                UserId = command.UserId,
                SubjectId = command.SubjectId,
                DailyGoalMinutes = command.DailyGoalMinutes
            };
            
            _mockMapper.Setup(m => m.Map<StudyPlanBean>(It.IsAny<StudyPlan>()))
                .Returns(expectedResult);
                
            var handler = new CreateStudyPlanCommandHandler(_mockRepository.Object,_mockUserRepository.Object, _mockMapper.Object);
            
            // Act
            var result = await handler.Handle(command, CancellationToken.None);
            
            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.UserId, result.UserId);
            Assert.Equal(command.SubjectId, result.SubjectId);
            Assert.Equal(command.DailyGoalMinutes, result.DailyGoalMinutes);
            
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<StudyPlan>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        
        [Fact]
        public async Task Handle_ShouldThrowException_WhenPlansOverlap()
        {
            // Arrange
            var command = new CreateStudyPlanCommand
            {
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
            
            _mockRepository.Setup(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()))
                .ReturnsAsync(true);
                
            var handler = new CreateStudyPlanCommandHandler(_mockRepository.Object, _mockUserRepository.Object, _mockMapper.Object);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(command, CancellationToken.None));
                
            Assert.Contains("计划时间与现有计划重叠", exception.Message);
            
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        
        [Fact]
        public async Task Handle_ShouldNotCheckOverlap_WhenDefaultPlan()
        {
            // Arrange
            var command = new CreateStudyPlanCommand
            {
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
            
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<StudyPlan>()))
                .Returns(Task.CompletedTask);
                
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(1);
                
            var expectedResult = new StudyPlanBean
            {
                UserId = command.UserId,
                SubjectId = command.SubjectId,
                DailyGoalMinutes = command.DailyGoalMinutes,
                IsDefault = true
            };
            
            _mockMapper.Setup(m => m.Map<StudyPlanBean>(It.IsAny<StudyPlan>()))
                .Returns(expectedResult);
                
            var handler = new CreateStudyPlanCommandHandler(_mockRepository.Object, _mockUserRepository.Object, _mockMapper.Object);
            
            // Act
            var result = await handler.Handle(command, CancellationToken.None);
            
            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsDefault);
            
            // 确认没有检查重叠
            _mockRepository.Verify(r => r.HasOverlappingPlansAsync(It.IsAny<StudyPlan>()), Times.Never);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<StudyPlan>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
} 