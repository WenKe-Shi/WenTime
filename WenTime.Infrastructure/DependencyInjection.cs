using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.Interfaces;
using WenTime.Core.Interfaces;
using WenTime.Infrastructure.Behaviors;
using WenTime.Infrastructure.Repositories;
using WenTime.Infrastructure.Services;

namespace WenTime.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // 注册 DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

            // 注册仓储
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IStudyRecordRepository, StudyRecordRepository>();
            services.AddScoped<ISubjectRepository, SubjectRepository>();
            services.AddScoped<IStudyPlanRepository, StudyPlanRepository>();
            services.AddScoped<IBadgeRepository, BadgeRepository>();
            services.AddScoped<IUserBadgeRepository, UserBadgeRepository>();
            services.AddScoped<IUser2SubjectRepository, User2SubjectRepository>();
            
            // 注册服务
            services.AddScoped<IAchievementService, AchievementService>();
            services.AddScoped<IExportService, ExportService>();

            return services;
        }
    }
}
