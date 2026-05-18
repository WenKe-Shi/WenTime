using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Users.Commands
{
    public class ResetUserDataCommandHandler : IRequestHandler<ResetUserDataCommand, UserBean>
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IUserBadgeRepository _userBadgeRepository;
        private readonly IMapper _mapper;

        public ResetUserDataCommandHandler(
            IUserRepository userRepository,
            IStudyRecordRepository studyRecordRepository,
            IStudyPlanRepository studyPlanRepository,
            IUserBadgeRepository userBadgeRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _studyRecordRepository = studyRecordRepository;
            _studyPlanRepository = studyPlanRepository;
            _userBadgeRepository = userBadgeRepository;
            _mapper = mapper;
        }

        public async Task<UserBean> Handle(ResetUserDataCommand request, CancellationToken cancellationToken)
        {
            // 验证执行操作的是否为管理员
            var admin = await _userRepository.GetByIdAsync(request.AdminId);
            if (admin == null)
            {
                throw new ResourceNotFoundException("管理员不存在");
            }
            
            if (admin.UserType != "SuperAdmin" && admin.UserType != "Admin")
            {
                throw new ForbiddenException("没有权限执行此操作");
            }
            
            // 获取要重置数据的用户
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"用户ID {request.UserId} 不存在");
            }
            
            // 普通管理员不能重置超级管理员或其他管理员的数据
            if (admin.UserType == "Admin" && (user.UserType == "SuperAdmin" || user.UserType == "Admin"))
            {
                throw new ForbiddenException("普通管理员无法重置超级管理员或其他管理员的数据");
            }

            // 重置学习记录
            if (request.ResetStudyRecords)
            {
                var records = await _studyRecordRepository.SelectAllByUserIdAsync(request.UserId);
                foreach (var record in records)
                {
                    _studyRecordRepository.Delete(record);
                }
                await _studyRecordRepository.SaveChangesAsync();
                
                // 重置用户的打卡统计信息
                user.LastCheckinDate = null;
                user.CurrentContinuousDays = 0;
                user.MaxContinuousDays = 0;
                user.Updated = DateTime.Now;
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();
            }
            
            // 重置学习计划
            if (request.ResetStudyPlans)
            {
                var plans = await _studyPlanRepository.GetAllActivePlansAsync(request.UserId);
                foreach (var plan in plans)
                {
                    plan.IsDeleted = true;
                    plan.Updated = DateTime.Now;
                    _studyPlanRepository.Update(plan);
                }
                await _studyPlanRepository.SaveChangesAsync();
            }
            
            // 重置徽章
            if (request.ResetBadges)
            {
                var userBadges = await _userBadgeRepository.GetUserBadgesAsync(request.UserId);
                foreach (var badge in userBadges)
                {
                    badge.IsDeleted = true;
                    badge.Updated = DateTime.Now;
                    _userBadgeRepository.Update(badge);
                }
                await _userBadgeRepository.SaveChangesAsync();
            }
            
            // 返回更新后的用户信息
            user = await _userRepository.GetByIdAsync(request.UserId);
            return _mapper.Map<UserBean>(user);
        }
    }
} 