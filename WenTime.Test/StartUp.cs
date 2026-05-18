using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Auth;
using WenTime.Core.Interfaces;
using WenTime.Infrastructure;
using WenTime.Infrastructure.Repositories;
using WenTime.Infrastructure.Services;

namespace WenTime.Test
{
    public class StartUp
    {
        public void ConfigureHost(IHostBuilder hostBuilder) =>
        hostBuilder.ConfigureServices(services =>
        {
            // 注册原有服务
            services.AddScoped<IWeChatAuthServices, WeChatAuthService>();
            
            // 添加DbContext
            services.AddDbContext<AppDbContext>();
                
            // 注册仓储
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IStudyRecordRepository, StudyRecordRepository>();
            services.AddScoped<ISubjectRepository, SubjectRepository>();
            services.AddScoped<IStudyPlanRepository, StudyPlanRepository>();
            
            // 注册AutoMapper
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        });
    }
}
