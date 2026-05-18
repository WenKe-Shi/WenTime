using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Application.StudyRecords.Queries
{
    public class ExportStudyRecordsQueryHandler : IRequestHandler<ExportStudyRecordsQuery, StudyRecordExportDTO>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ExportStudyRecordsQueryHandler> _logger;

        public ExportStudyRecordsQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IUserRepository userRepository,
            IMapper mapper,
            ILogger<ExportStudyRecordsQueryHandler> logger)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StudyRecordExportDTO> Handle(ExportStudyRecordsQuery request, CancellationToken cancellationToken)
        {
            // 验证日期范围
            if (request.StartDate > request.EndDate)
            {
                throw new ValidationException("开始日期不能晚于结束日期");
            }

            // 获取用户信息
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }

            // 获取时间范围内的学习记录
            var studyRecords = await _studyRecordRepository.GetDailyStudyMinutesAsync(
                request.UserId, request.StartDate, request.EndDate);

            // 获取详细记录
            var detailedRecords = await _studyRecordRepository.SelectAllByUserIdAsync(request.UserId);
            var recordsInRange = detailedRecords.Where(r => 
                r.StudyDate >= request.StartDate && r.StudyDate <= request.EndDate).ToList();

            // 获取科目信息
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);

            // 创建导出DTO
            var exportDto = new StudyRecordExportDTO
            {
                UserId = request.UserId,
                UserName = user.UserName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalStudyMinutes = studyRecords.Values.Sum(),
                TotalDays = (int)(request.EndDate - request.StartDate).TotalDays + 1,
                CompletedDays = studyRecords.Count,
                AverageMinutesPerDay = studyRecords.Count > 0 
                    ? (double)studyRecords.Values.Sum() / studyRecords.Count 
                    : 0
            };

            // 添加详细记录
            foreach (var record in recordsInRange)
            {
                var subjectName = subjectDict.ContainsKey(record.SubjectId) 
                    ? subjectDict[record.SubjectId].Name 
                    : "未知科目";

                exportDto.Records.Add(new StudyRecordExportItemDTO
                {
                    StudyDate = record.StudyDate,
                    SubjectName = subjectName,
                    StudyMinutes = record.StudyMinutes,
                    Content = record.Content
                });
            }

            _logger.LogInformation("用户 {UserId} 导出了从 {StartDate} 到 {EndDate} 的学习记录", 
                request.UserId, request.StartDate, request.EndDate);

            return exportDto;
        }
    }
} 