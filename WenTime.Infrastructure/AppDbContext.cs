using Microsoft.EntityFrameworkCore;
using WenTime.Core.Models;

namespace WenTime.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<StudyRecord> StudyRecords => Set<StudyRecord>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<StudyPlan> StudyPlans => Set<StudyPlan>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<UserBadge> UserBadges => Set<UserBadge>();
        public DbSet<User2Subject> User2Subjects => Set<User2Subject>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 应用所有实现了 IEntityTypeConfiguration<T> 的配置类
            modelBuilder.Entity<User>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            
            // 设置 UserBadge 的唯一约束
            modelBuilder.Entity<UserBadge>()
                .HasIndex(ub => new { ub.UserID, ub.BadgeID })
                .IsUnique();
                
            // 设置 User2Subject 的唯一约束
            modelBuilder.Entity<User2Subject>()
                .HasIndex(us => new { us.UserId, us.SubjectId })
                .IsUnique();
                
            // 设置关系
            modelBuilder.Entity<User2Subject>()
                .HasOne(us => us.User)
                .WithMany()
                .HasForeignKey(us => us.UserId);
                
            modelBuilder.Entity<User2Subject>()
                .HasOne(us => us.Subject)
                .WithMany()
                .HasForeignKey(us => us.SubjectId);
        }
    }
}
