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
    /// 搜索打卡记录的查询
    /// </summary>
    public class SearchStudyRecordsQuery : IRequest<StudyRecordSearchResultBean>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 科目ID（可选）
        /// </summary>
        public int? SubjectId { get; set; }
        
        /// <summary>
        /// 是否番茄钟打卡（可选）
        /// </summary>
        public bool? IsTomatoClock { get; set; }
        
        /// <summary>
        /// 是否补打卡（可选）
        /// </summary>
        public bool? IsMakeupRecord { get; set; }
        
        /// <summary>
        /// 开始日期（可选）
        /// </summary>
        public DateTime? StartDate { get; set; }
        
        /// <summary>
        /// 结束日期（可选）
        /// </summary>
        public DateTime? EndDate { get; set; }
        
        /// <summary>
        /// 内容关键词（可选）
        /// </summary>
        public string Keyword { get; set; }
        
        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; } = 20;
        
        /// <summary>
        /// 页码（从1开始）
        /// </summary>
        public int PageIndex { get; set; } = 1;
    }
    
    /// <summary>
    /// 处理SearchStudyRecordsQuery的处理程序
    /// </summary>
    public class SearchStudyRecordsQueryHandler : IRequestHandler<SearchStudyRecordsQuery, StudyRecordSearchResultBean>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUserRepository _userRepository;
        
        public SearchStudyRecordsQueryHandler(
            IStudyRecordRepository studyRecordRepository,
            ISubjectRepository subjectRepository,
            IUserRepository userRepository)
        {
            _studyRecordRepository = studyRecordRepository;
            _subjectRepository = subjectRepository;
            _userRepository = userRepository;
        }
        
        public async Task<StudyRecordSearchResultBean> Handle(SearchStudyRecordsQuery request, CancellationToken cancellationToken)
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
            
            // 获取所有符合条件的记录
            var allRecords = await _studyRecordRepository.SelectAllByUserIdAsync(request.UserId);
            var filteredRecords = allRecords.AsQueryable();
            
            // 应用过滤条件
            if (request.SubjectId.HasValue)
            {
                filteredRecords = filteredRecords.Where(r => r.SubjectId == request.SubjectId.Value);
            }
            
            if (request.IsTomatoClock.HasValue)
            {
                filteredRecords = filteredRecords.Where(r => r.IsTomatoClock == request.IsTomatoClock.Value);
            }
            
            // 筛选补打卡记录
            if (request.IsMakeupRecord.HasValue)
            {
                filteredRecords = filteredRecords.Where(r => r.IsMakeupRecord == request.IsMakeupRecord.Value);
            }
            
            if (request.StartDate.HasValue)
            {
                filteredRecords = filteredRecords.Where(r => r.StudyDate.HasValue && r.StudyDate.Value.Date >= request.StartDate.Value.Date);
            }
            
            if (request.EndDate.HasValue)
            {
                filteredRecords = filteredRecords.Where(r => r.StudyDate.HasValue && r.StudyDate.Value.Date <= request.EndDate.Value.Date);
            }
            
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                filteredRecords = filteredRecords.Where(r => 
                    (r.Content != null && r.Content.Contains(request.Keyword)) || 
                    (r.Comment != null && r.Comment.Contains(request.Keyword)));
            }
            
            // 获取总记录数
            int totalRecords = filteredRecords.Count();
            
            // 计算总页数
            int totalPages = (int)Math.Ceiling(totalRecords / (double)request.PageSize);
            
            // 分页和排序
            var pagedRecords = filteredRecords
                .OrderByDescending(r => r.StudyDate)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            
            // 获取所有科目信息用于填充科目名称
            var subjects = await _subjectRepository.GetAllByUserIdAsync(request.UserId);
            var subjectDict = subjects.ToDictionary(s => s.Id, s => s);
            
            // 转换为DTO
            var records = new List<StudyRecordDetailBean>();
            foreach (var record in pagedRecords)
            {
                string subjectName = "未知科目";
                if (subjectDict.TryGetValue(record.SubjectId, out var subject))
                {
                    subjectName = subject.Name;
                }
                
                records.Add(new StudyRecordDetailBean
                {
                    Id = record.Id,
                    SubjectId = record.SubjectId,
                    SubjectName = subjectName,
                    StudyMinutes = record.StudyMinutes,
                    StudyDate = record.StudyDate,
                    Content = record.Content,
                    IsTomatoClock = record.IsTomatoClock,
                    ImageUrl = record.ImageUrl,
                    IsMakeupRecord = record.IsMakeupRecord,
                    Comment = record.Comment,
                    Created = record.Created
                });
            }
            
            // 创建结果
            return new StudyRecordSearchResultBean
            {
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = request.PageIndex,
                Records = records
            };
        }
    }
} 