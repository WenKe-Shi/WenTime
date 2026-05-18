using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyRecords.Commands
{
    public class CreateStudyRecordCommandHandler : IRequestHandler<CreateStudyRecordCommand, long>
    {
        private readonly IStudyRecordRepository _repository;
        private readonly IAchievementService _achievementService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CreateStudyRecordCommandHandler> _logger;
        private IMapper _mapper;
        
        public CreateStudyRecordCommandHandler(
            IStudyRecordRepository repository, 
            IAchievementService achievementService, 
            IUserRepository userRepository, 
            IMapper mapper,
            ILogger<CreateStudyRecordCommandHandler> logger)
        {
            _repository = repository;
            _achievementService = achievementService;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<long> Handle(CreateStudyRecordCommand request, CancellationToken cancellationToken)
        {
            if (request.studyRecord == null)
            {
                throw new ValidationException("学习记录不能为空");
            }
            
            if (request.studyRecord.StudyMinutes <= 0)
            {
                throw new ValidationException("学习分钟数必须大于0");
            }
            
            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.studyRecord.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.studyRecord.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法创建学习记录");
            }
            
            //接受传过来的studyRecord参数
            var bean = request.studyRecord;
            //使用AutoMapper转换成StudyRecord
            var studyRecord = _mapper.Map<StudyRecord>(bean);
            studyRecord.Created = DateTime.Now;
            studyRecord.Updated = DateTime.Now;
            studyRecord.IsDeleted = false;
            
            // 处理补打卡相关逻辑
            if (studyRecord.IsMakeupRecord)
            {
                // 如果是补打卡，但没有指定学习日期，则不更新用户的打卡连续天数
                if (!studyRecord.StudyDate.HasValue)
                {
                    // 补打卡必须指定学习日期
                    throw new ValidationException("补打卡记录必须指定学习日期");
                }
                
                // 验证补打卡日期不能是未来日期
                if (studyRecord.StudyDate.Value.Date > DateTime.Now.Date)
                {
                    throw new ValidationException("补打卡日期不能是未来日期");
                }
                
                // 确保补打卡有备注说明原因
                if (string.IsNullOrWhiteSpace(studyRecord.Comment))
                {
                    throw new ValidationException("补打卡记录必须填写原因或备注");
                }
            }
            else
            {
                // 非补打卡记录，设置学习日期为当前日期
                studyRecord.StudyDate = studyRecord.StudyDate ?? DateTime.Now;
            }
            
            //调用repository Insert StudyRecord
            var result = await _repository.AddAsync(studyRecord);
            
            try
            {
                // 只有非补打卡记录才更新连续打卡信息
                if (!studyRecord.IsMakeupRecord)
                {
                    //检查更新user表的连续打卡天数
                    await _userRepository.UpdateUserInfoAfterCheckin(result.record.UserId);
                    
                    //更新成就徽章
                    if (result.isNewCheckin)
                    {
                        //检查打卡之后用户成就是否满足
                        await _achievementService.CheckAchievementsAfterCheckinAsync(bean.UserId, bean.SubjectId, bean.StudyMinutes);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常但不影响主流程
                _logger.LogWarning(ex, "处理用户成就或打卡数据时发生错误，用户ID: {UserId}, 科目ID: {SubjectId}", bean.UserId, bean.SubjectId);
            }
            
            return studyRecord.Id;
        }
    }
}
