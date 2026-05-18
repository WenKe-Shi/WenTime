using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Subjects.Commands
{
    public class CreateSubjectCommandHandler : IRequestHandler<CreateSubjectCommand, int>
    {
        private readonly ISubjectRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly IUser2SubjectRepository _user2SubjectRepository;
        private IMapper _mapper;
        
        public CreateSubjectCommandHandler(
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
        
        public async Task<int> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
        {
            // 检查用户状态
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法创建科目");
            }
            
            // 根据名称检查科目是否已存在
            var existingSubject = await _repository.GetByNameAsync(request.SubjectName);
            
            if (existingSubject != null)
            {
                // 科目已存在，检查用户是否已关联该科目
                var existingRelation = await _user2SubjectRepository.GetByUserIdAndSubjectIdAsync(request.UserId, existingSubject.Id);
                
                if (existingRelation != null)
                {
                    // 用户已关联该科目，直接返回科目ID
                    return existingSubject.Id;
                }
                
                // 科目存在但用户未关联，创建关联关系
                var user2Subject = new User2Subject
                {
                    UserId = request.UserId,
                    SubjectId = existingSubject.Id,
                };
                
                await _user2SubjectRepository.AddAsync(user2Subject);
                await _user2SubjectRepository.SaveChangesAsync();
                
                return existingSubject.Id;
            }
            else
            {
                // 科目不存在，创建新科目
                var newSubject = new Subject
                {
                    Name = request.SubjectName,
                    Code = request.SubjectCode ?? DateTime.Today.Ticks.ToString(),
                    Created = DateTime.Now,
                    Updated = DateTime.Now,
                    IsDeleted = false
                };
                
                await _repository.AddAsync(newSubject);
                await _repository.SaveChangesAsync();
                
                // 创建用户与科目的关联
                var user2Subject = new User2Subject
                {
                    UserId = request.UserId,
                    SubjectId = newSubject.Id,
                };
                
                await _user2SubjectRepository.AddAsync(user2Subject);
                await _user2SubjectRepository.SaveChangesAsync();
                
                return newSubject.Id;
            }
        }
    }
}
