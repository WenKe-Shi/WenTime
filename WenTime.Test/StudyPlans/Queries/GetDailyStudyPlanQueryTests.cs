using AutoMapper;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyPlans.Queries;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Test.StudyPlans.Queries
{
    public class GetDailyStudyPlanQueryTests
    {
        private readonly Mock<IStudyPlanRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        
        public GetDailyStudyPlanQueryTests()
        {
            _mockRepository = new Mock<IStudyPlanRepository>();
            _mockMapper = new Mock<IMapper>();
        }
        
    }
} 