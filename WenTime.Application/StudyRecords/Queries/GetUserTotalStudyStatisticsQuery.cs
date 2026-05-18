using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyRecords.Queries
{
    public class GetUserTotalStudyStatisticsQuery : IRequest<UserTotalStudyStatisticsBean>
    {
        public int UserId { get; set; }
    }

    public class GetUserTotalStudyStatisticsQueryHandler : IRequestHandler<GetUserTotalStudyStatisticsQuery, UserTotalStudyStatisticsBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUserBadgeRepository _userBadgeRepository;
        private readonly IBadgeRepository _badgeRepository;
        private readonly IMapper _mapper;

        public GetUserTotalStudyStatisticsQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IUserBadgeRepository userBadgeRepository,
            IBadgeRepository badgeRepository,
            IMapper mapper)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _userBadgeRepository = userBadgeRepository;
            _badgeRepository = badgeRepository;
            _mapper = mapper;
        }

        public async Task<UserTotalStudyStatisticsBean> Handle(GetUserTotalStudyStatisticsQuery request, CancellationToken cancellationToken)
        {
            // 获取用户所有的学习记录
            var allRecords = await _studyRecordRepository.SelectAllByUserIdAsync(request.UserId);
            var recordsList = allRecords.ToList();

            // 获取科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);

            // 计算每个科目的学习时间
            var subjectMinutes = new Dictionary<string, int>();
            foreach (var record in recordsList)
            {
                var subjectName = subjectDict.ContainsKey(record.SubjectId)
                    ? subjectDict[record.SubjectId].Name
                    : "未知科目";

                if (!subjectMinutes.ContainsKey(subjectName))
                {
                    subjectMinutes[subjectName] = 0;
                }

                subjectMinutes[subjectName] += record.StudyMinutes;
            }

            // 获取总学习时间
            var totalStudyMinutes = await _studyRecordRepository.GetTotalStudyMinutesAsync(request.UserId);
            
            // 获取总打卡天数
            var totalCompletedDays = await _studyRecordRepository.GetTotalStudyDaysAsync(request.UserId);
            
            // 获取当前连续打卡天数
            var currentStreakDays = await _studyRecordRepository.GetCurrentStreakDaysAsync(request.UserId, DateTime.Today);
            
            // 获取最长连续打卡天数
            var maxStreakDays = await _studyRecordRepository.GetMaxStreakDaysAsync(request.UserId);
            
            // 获取首次打卡日期
            var firstStudyDate = await _studyRecordRepository.GetFirstStudyDateAsync(request.UserId);
            
            // 获取最后打卡日期
            var lastStudyDate = await _studyRecordRepository.GetLastStudyDateAsync(request.UserId);

            // 获取所有成就相关的数据
            var badges = await GetUserBadgesProgressAsync(request.UserId);

            // 创建统计结果
            var result = new UserTotalStudyStatisticsBean
            {
                UserId = request.UserId,
                TotalStudyMinutes = totalStudyMinutes,
                TotalCompletedDays = totalCompletedDays,
                CurrentStreakDays = currentStreakDays,
                MaxStreakDays = maxStreakDays,
                FirstStudyDate = firstStudyDate,
                LastStudyDate = lastStudyDate,
                SubjectMinutes = subjectMinutes,
                Badges = badges
            };

            return result;
        }
        
        /// <summary>
        /// 获取用户徽章进度，每种类型只获取一个
        /// </summary>
        private async Task<List<UserBadgeBean>> GetUserBadgesProgressAsync(int userId)
        {
            var result = new List<UserBadgeBean>();
            
            // 获取用户的所有徽章状态
            var userBadges = await _userBadgeRepository.GetUserBadgesAsync(userId);
            
            // 获取所有可用的徽章类型
            var conditionTypes = userBadges
                .Where(ub => ub.Badge != null)
                .Select(ub => ub.Badge.ConditionType)
                .Distinct()
                .ToList();
                
            // 对于每种类型的徽章
            foreach (var conditionType in conditionTypes)
            {
                // 获取当前用户在这种类型的统计数据
                int currentValue = await GetCurrentValueForConditionTypeAsync(userId, conditionType);
                
                // 获取该类型的所有徽章，并按条件值排序
                var badgesOfType = await _badgeRepository.GetBadgesByConditionTypeAsync(conditionType);
                var typeBadges = badgesOfType.OrderBy(b => b.ConditionValue).ToList();
                
                // 如果是科目相关的徽章，需要按科目分组处理
                if (conditionType == AchievementConditionType.SUBJECT_MINUTES.ToString())
                {
                    await HandleSubjectBadgesAsync(userId, typeBadges, result);
                    continue;
                }
                
                // 找到最后一个已获得的徽章和下一个未获得的徽章
                Badge nextBadge = null;
                Badge lastAcquiredBadge = null;
                
                // 获取用户该类型的所有徽章状态
                var userBadgesOfType = userBadges
                    .Where(ub => ub.Badge != null && ub.Badge.ConditionType == conditionType)
                    .OrderBy(ub => ub.Badge.ConditionValue)
                    .ToList();
                
                // 找到最后一个已获得的徽章
                var acquiredBadges = userBadgesOfType.Where(ub => ub.AcquiredDate.HasValue).ToList();
                if (acquiredBadges.Any())
                {
                    lastAcquiredBadge = acquiredBadges.OrderByDescending(ub => ub.Badge.ConditionValue).First().Badge;
                    
                    // 找到下一个未获得的徽章
                    var possibleNextBadges = typeBadges
                        .Where(b => b.ConditionValue > lastAcquiredBadge.ConditionValue)
                        .OrderBy(b => b.ConditionValue)
                        .ToList();
                    
                    if (possibleNextBadges.Any())
                    {
                        nextBadge = possibleNextBadges.First();
                    }
                }
                else
                {
                    // 如果没有已获得的徽章，则取条件值最小的作为下一个目标
                    if (typeBadges.Any())
                    {
                        nextBadge = typeBadges.First();
                    }
                }
                
                // 如果找到了下一个徽章，添加到结果中
                if (nextBadge != null)
                {
                    var userBadge = userBadgesOfType
                        .FirstOrDefault(ub => ub.BadgeID == nextBadge.Id) 
                        ?? new UserBadge
                           {
                               UserID = userId,
                               BadgeID = nextBadge.Id,
                               Badge = nextBadge,
                               CurrentProgress = currentValue,
                               AcquiredDate = null
                           };
                    
                    // 计算进度百分比
                    int progressPercentage = nextBadge.ConditionValue > 0 
                        ? Math.Min(100, (int)(currentValue * 100 / nextBadge.ConditionValue)) 
                        : 0;
                    
                    result.Add(new UserBadgeBean
                    {
                        UserId = userId,
                        BadgeId = nextBadge.Id,
                        BadgeName = nextBadge.Name,
                        BadgeDescription = nextBadge.Description,
                        BadgeIconUrl = nextBadge.IconUrl,
                        BadgeConditionType = nextBadge.ConditionType,
                        BadgeLevel = nextBadge.Level,
                        BadgeConditionValue = nextBadge.ConditionValue,
                        CurrentProgress = currentValue,
                        BadgeProgressPercentage = progressPercentage,
                        AcquiredDate = userBadge.AcquiredDate?.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
                // 如果没有下一个徽章但有已获得的最高级徽章，则显示最高级徽章
                else if (lastAcquiredBadge != null)
                {
                    var userBadge = userBadgesOfType
                        .First(ub => ub.BadgeID == lastAcquiredBadge.Id);
                    
                    result.Add(new UserBadgeBean
                    {
                        UserId = userId,
                        BadgeId = lastAcquiredBadge.Id,
                        BadgeName = lastAcquiredBadge.Name,
                        BadgeDescription = lastAcquiredBadge.Description,
                        BadgeIconUrl = lastAcquiredBadge.IconUrl,
                        BadgeConditionType = lastAcquiredBadge.ConditionType,
                        BadgeLevel = lastAcquiredBadge.Level,
                        BadgeConditionValue = lastAcquiredBadge.ConditionValue,
                        CurrentProgress = currentValue,
                        BadgeProgressPercentage = 100, // 已达成
                        AcquiredDate = userBadge.AcquiredDate?.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// 处理科目相关的徽章
        /// </summary>
        private async Task HandleSubjectBadgesAsync(int userId, List<Badge> subjectBadges, List<UserBadgeBean> result)
        {
            // 按科目分组
            var badgesBySubject = subjectBadges
                .Where(b => !string.IsNullOrEmpty(b.SubjectCode))
                .GroupBy(b => b.SubjectCode)
                .ToDictionary(g => g.Key, g => g.OrderBy(b => b.ConditionValue).ToList());
            
            // 获取用户所有科目的徽章状态
            var userBadges = await _userBadgeRepository.GetUserBadgesAsync(userId);
            
            // 获取所有科目的学习时间
            var subjects = await _subjectRepository.GetAllByUserIdAsync(userId);
            var allRecords = await _studyRecordRepository.SelectAllByUserIdAsync(userId);
            
            // 计算每个科目的学习时间
            var subjectMinutes = new Dictionary<string, int>();
            
            foreach (var subject in subjects)
            {
                int minutes = allRecords
                    .Where(r => r.SubjectId == subject.Id)
                    .Sum(r => r.StudyMinutes);
                
                subjectMinutes[subject.Name] = minutes;
            }
            
            // 处理每个科目的徽章
            foreach (var kvp in badgesBySubject)
            {
                string subjectCode = kvp.Key;
                var badges = kvp.Value;
                
                // 如果没有该科目的数据，跳过
                if (!subjectMinutes.ContainsKey(subjectCode))
                {
                    continue;
                }
                
                int currentValue = subjectMinutes[subjectCode];
                
                // 找到最后一个已获得的徽章和下一个未获得的徽章
                Badge nextBadge = null;
                Badge lastAcquiredBadge = null;
                
                // 获取用户该科目的所有徽章状态
                var userBadgesOfSubject = userBadges
                    .Where(ub => ub.Badge != null && 
                           ub.Badge.ConditionType == AchievementConditionType.SUBJECT_MINUTES.ToString() && 
                           ub.Badge.SubjectCode == subjectCode)
                    .OrderBy(ub => ub.Badge.ConditionValue)
                    .ToList();
                
                // 找到最后一个已获得的徽章
                var acquiredBadges = userBadgesOfSubject.Where(ub => ub.AcquiredDate.HasValue).ToList();
                if (acquiredBadges.Any())
                {
                    lastAcquiredBadge = acquiredBadges.OrderByDescending(ub => ub.Badge.ConditionValue).First().Badge;
                    
                    // 找到下一个未获得的徽章
                    var possibleNextBadges = badges
                        .Where(b => b.ConditionValue > lastAcquiredBadge.ConditionValue)
                        .OrderBy(b => b.ConditionValue)
                        .ToList();
                    
                    if (possibleNextBadges.Any())
                    {
                        nextBadge = possibleNextBadges.First();
                    }
                }
                else
                {
                    // 如果没有已获得的徽章，则取条件值最小的作为下一个目标
                    if (badges.Any())
                    {
                        nextBadge = badges.First();
                    }
                }
                
                // 如果找到了下一个徽章，添加到结果中
                if (nextBadge != null)
                {
                    var userBadge = userBadgesOfSubject
                        .FirstOrDefault(ub => ub.BadgeID == nextBadge.Id) 
                        ?? new UserBadge
                           {
                               UserID = userId,
                               BadgeID = nextBadge.Id,
                               Badge = nextBadge,
                               CurrentProgress = currentValue,
                               AcquiredDate = null
                           };
                    
                    // 计算进度百分比
                    int progressPercentage = nextBadge.ConditionValue > 0 
                        ? Math.Min(100, (int)(currentValue * 100 / nextBadge.ConditionValue)) 
                        : 0;
                    
                    result.Add(new UserBadgeBean
                    {
                        UserId = userId,
                        BadgeId = nextBadge.Id,
                        BadgeName = nextBadge.Name,
                        BadgeDescription = nextBadge.Description,
                        BadgeIconUrl = nextBadge.IconUrl,
                        BadgeConditionType = nextBadge.ConditionType,
                        BadgeLevel = nextBadge.Level,
                        BadgeConditionValue = nextBadge.ConditionValue,
                        CurrentProgress = currentValue,
                        BadgeProgressPercentage = progressPercentage,
                        AcquiredDate = userBadge.AcquiredDate?.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
                // 如果没有下一个徽章但有已获得的最高级徽章，则显示最高级徽章
                else if (lastAcquiredBadge != null)
                {
                    var userBadge = userBadgesOfSubject
                        .First(ub => ub.BadgeID == lastAcquiredBadge.Id);
                    
                    result.Add(new UserBadgeBean
                    {
                        UserId = userId,
                        BadgeId = lastAcquiredBadge.Id,
                        BadgeName = lastAcquiredBadge.Name,
                        BadgeDescription = lastAcquiredBadge.Description,
                        BadgeIconUrl = lastAcquiredBadge.IconUrl,
                        BadgeConditionType = lastAcquiredBadge.ConditionType,
                        BadgeLevel = lastAcquiredBadge.Level,
                        BadgeConditionValue = lastAcquiredBadge.ConditionValue,
                        CurrentProgress = currentValue,
                        BadgeProgressPercentage = 100, // 已达成
                        AcquiredDate = userBadge.AcquiredDate?.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
        }
        
        /// <summary>
        /// 获取用户在特定条件类型下的当前值
        /// </summary>
        private async Task<int> GetCurrentValueForConditionTypeAsync(int userId, string conditionType)
        {
            // 将字符串转换为枚举
            if (!Enum.TryParse<AchievementConditionType>(conditionType, out var conditionTypeEnum))
            {
                return 0;
            }
            
            // 获取当前用户的统计数据
            switch (conditionTypeEnum)
            {
                case AchievementConditionType.STREAK_DAYS:
                    return await _studyRecordRepository.GetCurrentStreakDaysAsync(userId, DateTime.Today);
                    
                case AchievementConditionType.TOTAL_DAYS:
                    return await _studyRecordRepository.GetTotalStudyDaysAsync(userId);
                    
                case AchievementConditionType.TOTAL_MINUTES:
                    return await _studyRecordRepository.GetTotalStudyMinutesAsync(userId);
                    
                case AchievementConditionType.DAILY_MINUTES:
                    // 获取用户最大单日学习时长
                    return await _studyRecordRepository.GetMaxDailyStudyMinutesAsync(userId);
                    
                default:
                    return 0;
            }
        }
    }
} 