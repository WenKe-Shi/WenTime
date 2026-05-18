using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Subjects.Commands
{
    public class UpdateSubjectCommand:IRequest<SubjectBean>
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public string SubjectName {  get; set; }
        public string? SubjectCode {  get; set; }
    }

    public class UpdateSubjectCommandHandler : IRequestHandler<UpdateSubjectCommand, SubjectBean>
    {
        private readonly ISubjectRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly IUser2SubjectRepository _user2SubjectRepository;
        private IMapper _mapper;
        
        public UpdateSubjectCommandHandler(
            ISubjectRepository repository,
            IUserRepository userRepository,
            IUser2SubjectRepository user2SubjectRepository,
            IMapper mapper)
        {
            _repository = repository;
            _userRepository = userRepository;
            _user2SubjectRepository = user2SubjectRepository;
            _mapper = mapper;
        }
        
        public async Task<SubjectBean> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
        {
            // 获取科目信息
            var subject = await _repository.GetByIdAsync(request.Id);
            if (subject == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的科目");
            }

            // 验证用户对该科目的关联关系
            var userSubjectRelation = await _user2SubjectRepository.GetByUserIdAndSubjectIdAsync(request.UserId, request.Id);
            if (userSubjectRelation == null)
            {
                throw new ForbiddenException("您没有权限修改此科目");
            }
            
            // 检查是否有其他用户在使用该科目
            var allSubjectRelations = await _user2SubjectRepository.GetAllAsync();
            var otherUserRelations = allSubjectRelations
                .Where(r => r.SubjectId == request.Id && 
                            r.UserId != request.UserId)
                .ToList();
            
            // 如果有其他用户使用该科目，创建新科目而不是更新
            if (otherUserRelations.Any())
            {
                // 创建新科目
                var newSubject = new Subject
                {
                    Name = request.SubjectName,
                    Code = subject.Code, // 保持原来的代码
                    Created = DateTime.Now,
                    Updated = DateTime.Now,
                    IsDeleted = false
                };
                
                // 保存新科目
                await _repository.AddAsync(newSubject);
                await _repository.SaveChangesAsync();
                
                // 更新用户的关联
                userSubjectRelation.SubjectId = newSubject.Id;
                _user2SubjectRepository.Update(userSubjectRelation);
                await _user2SubjectRepository.SaveChangesAsync();
                
                // 返回新科目信息
                var result = _mapper.Map<SubjectBean>(newSubject);
                result.UserId = request.UserId;
                return result;
            }
            else
            {
                // 只有该用户使用此科目，更新科目名称
                subject.Name = request.SubjectName; // 只更新名称
                subject.Updated = DateTime.Now;
                
                _repository.Update(subject);
                await _repository.SaveChangesAsync();
                
                // 返回更新后的科目信息
                var result = _mapper.Map<SubjectBean>(subject);
                result.UserId = request.UserId;
                return result;
            }
        }
    }
}
