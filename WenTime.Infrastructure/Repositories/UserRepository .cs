using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;
using WenTime.Core.Interfaces;
using Microsoft.EntityFrameworkCore.Query;
using WenTime.Core.Exceptions;
using WenTime.Core.Enums;

namespace WenTime.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>,IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<User> GetByUserNameAsync(string userName)
        {
            return await _context.Users.Where(t => t.UserName == userName).FirstOrDefaultAsync();
        }

        public async Task<User> GetByWeChatOpenIdAsync(string openId)
        {
            return await _context.Users.Where(t => t.OpenId == openId).FirstOrDefaultAsync();
        }

        public async Task UpdateUserInfoAfterCheckin(int userId)
        {
            //修改user信息
            // 获取当前服务器时间（统一时区）
            var today = DateTime.UtcNow.Date;

            // 查询用户数据
            var user = await _context.Users.FindAsync(userId);
            if (user == null) throw new ResourceNotFoundException($"找不到ID为{userId}的用户信息");

            // 如果今天已打卡，直接返回
            if (user.LastCheckinDate == today)
                return;

            // 更新最后打卡日期
            var previousCheckinDate = user.LastCheckinDate;
            user.LastCheckinDate = today;

            // 如果之前有打卡记录，并且是昨天，则连续天数+1
            if (previousCheckinDate.HasValue && previousCheckinDate.Value.Date == today.AddDays(-1))
            {
                // 连续打卡天数+1
                user.CurrentContinuousDays = (user.CurrentContinuousDays ?? 0) + 1;

                // 更新最大连续打卡天数
                if ((user.CurrentContinuousDays ?? 0) > (user.MaxContinuousDays ?? 0))
                {
                    user.MaxContinuousDays = user.CurrentContinuousDays;
                }
            }
            else
            {
                // 非连续打卡，重置连续天数为1
                user.CurrentContinuousDays = 1;

                // 如果是第一次打卡，设置最大连续打卡天数为1
                if (!user.MaxContinuousDays.HasValue || user.MaxContinuousDays.Value == 0)
                {
                    user.MaxContinuousDays = 1;
                }
            }

            // 更新用户数据
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 根据条件获取用户列表
        /// </summary>
        public async Task<(List<User> Users, int TotalCount)> GetUserListAsync(string? userType, string? status, string? keyword, int pageIndex, int pageSize)
        {
            // 构建基础查询
            var query = _context.Users.Where(u => !u.IsDeleted);
            
            // 应用筛选条件
            if (!string.IsNullOrEmpty(userType))
            {
                query = query.Where(u => u.UserType == userType);
            }
            
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(u => u.Status == status.ToString());
            }
            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(u => u.UserName.Contains(keyword));
            }
            
            // 获取总数
            var totalCount = await query.CountAsync();
            
            // 应用分页
            var users = await query
                .OrderByDescending(u => u.Created)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
                
            return (users, totalCount);
        }
    }
}
