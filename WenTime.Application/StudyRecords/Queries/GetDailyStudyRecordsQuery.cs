using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Interfaces;
using WenTime.Core.Exceptions;
using WenTime.Core.Models;
using WenTime.Core.Enums;

namespace WenTime.Application.StudyRecords.Queries
{
    /// <summary>
    /// 获取某一天的详细打卡记录查询
    /// </summary>
    public class GetDailyStudyRecordsQuery : IRequest<DailyStudyRecordsBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }
    }
    
    /// <summary>
    /// 处理GetDailyStudyRecordsQuery的处理程序
    /// </summary>
    public class GetDailyStudyRecordsQueryHandler : IRequestHandler<GetDailyStudyRecordsQuery, DailyStudyRecordsBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        
        public GetDailyStudyRecordsQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IMapper mapper,
            IUserRepository userRepository)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _mapper = mapper;
            _userRepository = userRepository;
        }
        
        public async Task<DailyStudyRecordsBean> Handle(GetDailyStudyRecordsQuery request, CancellationToken cancellationToken)
        {
            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法访问");
            }
            
            // 获取当天的打卡记录
            var dailyRecords = await _studyRecordRepository.GetWeeklyRecordsAsync(
                request.UserId, request.Date.Date, request.Date.Date);
            var recordsList = dailyRecords.ToList();
            
            // 如果没有记录，返回空列表
            if (!recordsList.Any())
            {
                return new DailyStudyRecordsBean 
                { 
                    Date = request.Date,
                    Records = new List<StudyRecordDetailBean>()
                };
            }
            
            // 获取所有科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);
            
            // 转换为DTO
            var recordDetails = new List<StudyRecordDetailBean>();
            foreach (var record in recordsList)
            {
                var detail = new StudyRecordDetailBean
                {
                    Id = record.Id,
                    SubjectId = record.SubjectId,
                    StudyMinutes = record.StudyMinutes,
                    StudyDate = record.StudyDate,
                    Content = record.Content,
                    IsTomatoClock = record.IsTomatoClock,
                    ImageUrl = record.ImageUrl,
                    IsMakeupRecord = record.IsMakeupRecord,
                    Comment = record.Comment,
                    Created = record.Created
                };
                
                // 设置科目名称
                if (subjectDict.TryGetValue(record.SubjectId, out var subject))
                {
                    detail.SubjectName = subject.Name;
                }
                else
                {
                    detail.SubjectName = "未知科目";
                }
                
                recordDetails.Add(detail);
            }
            
            // 创建结果
            return new DailyStudyRecordsBean
            {
                Date = request.Date,
                Records = recordDetails
            };
        }
    }
} 