using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Subjects.Commands
{
    /// <summary>
    /// 添加用户与科目关联的命令
    /// </summary>
    public class AddUser2SubjectCommand : IRequest<bool>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 科目ID
        /// </summary>
        public int SubjectId { get; set; }
    }
    
    /// <summary>
    /// 添加用户与科目关联的命令处理程序
    /// </summary>
    public class AddUser2SubjectCommandHandler : IRequestHandler<AddUser2SubjectCommand, bool>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUser2SubjectRepository _user2SubjectRepository;
        private readonly IUserRepository _userRepository;
        
        public AddUser2SubjectCommandHandler(
            ISubjectRepository subjectRepository,
            IUser2SubjectRepository user2SubjectRepository,
            IUserRepository userRepository)
        {
            _subjectRepository = subjectRepository;
            _user2SubjectRepository = user2SubjectRepository;
            _userRepository = userRepository;
        }
        
        public async Task<bool> Handle(AddUser2SubjectCommand request, CancellationToken cancellationToken)
        {
            // 验证用户是否存在且状态正常
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.UserId}的用户");
            }
            
            if (user.Status != UserStatusType.Active)
            {
                throw new ForbiddenException($"用户账号状态为{user.Status}，无法添加科目关联");
            }
            
            // 验证科目是否存在
            var subject = await _subjectRepository.GetByIdAsync(request.SubjectId);
            if (subject == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.SubjectId}的科目");
            }
            
            // 检查关联是否已存在
            var existingRelation = await _user2SubjectRepository.GetByUserIdAndSubjectIdAsync(request.UserId, request.SubjectId);
            if (existingRelation != null)
            {
                // 关联已存在且未被删除，无需操作
                return true;
            }
            
            // 创建新的关联关系
            var newRelation = new User2Subject
            {
                UserId = request.UserId,
                SubjectId = request.SubjectId,
            };
            
            // 保存关联
            await _user2SubjectRepository.AddAsync(newRelation);
            await _user2SubjectRepository.SaveChangesAsync();
            
            return true;
        }
    }
} 