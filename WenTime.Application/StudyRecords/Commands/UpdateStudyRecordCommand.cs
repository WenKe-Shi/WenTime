using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyPlans.Commands;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.StudyRecords.Commands
{
    public class UpdateStudyRecordCommand : IRequest<StudyRecordBean>
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SubjectId { get; set; }
        public DateTime? StudyDate { get; set; }//学习时间
        public int StudyMinutes { get; set; }//有效学习分钟数
        public string Content { get; set; }//学习内容
        public string? ImageUrl { get; set; }
        public bool? IsTomatoClock { get; set; }
    }


    public class UpdateStudyRecordCommandHandler : IRequestHandler<UpdateStudyRecordCommand, StudyRecordBean>
    {
        private readonly IStudyRecordRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UpdateStudyRecordCommandHandler(
            IStudyRecordRepository studyRecordRepository, 
            IUserRepository userRepository,
            IMapper mapper)
        {
            _repository = studyRecordRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<StudyRecordBean> Handle(UpdateStudyRecordCommand request, CancellationToken cancellationToken)
        {
            if (request.StudyMinutes <= 0)
            {
                throw new ValidationException("每日学习分钟数必须大于0");
            }
            if (string.IsNullOrEmpty(request.Content))
            {
                throw new ValidationException("学习记录内容不能为空");
            }

            // 验证用户状态
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法更新学习记录");
            }

            var studyRecord = await _repository.GetByIdAsync(request.Id);
            if (studyRecord == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的学习记录");
            }

            if (studyRecord.UserId != request.UserId)
            {
                throw new ForbiddenException("无法修改其他用户的学习记录");
            }

            // 保存旧日期范围，仅用于记录
            var oldStartDate = studyRecord.StudyDate;

            // 更新计划属性
            studyRecord.SubjectId = request.SubjectId;
            studyRecord.UserId = request.UserId;
            studyRecord.StudyDate = request.StudyDate;
            studyRecord.StudyMinutes = request.StudyMinutes;
            studyRecord.Content = request.Content;
            studyRecord.ImageUrl = !string.IsNullOrEmpty(request.ImageUrl) ? request.ImageUrl : studyRecord.ImageUrl;
            studyRecord.IsTomatoClock = request.IsTomatoClock.HasValue ? request.IsTomatoClock.Value : studyRecord.IsTomatoClock;


            _repository.Update(studyRecord);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StudyRecordBean>(studyRecord);
        }
    }
}
