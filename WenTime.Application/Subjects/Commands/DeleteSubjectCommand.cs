using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Application.Subjects.Commands
{
    /// <summary>
    /// 删除科目命令
    /// </summary>
    public class DeleteSubjectCommand : IRequest<bool>
    {
        /// <summary>
        /// 科目ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 用户ID（用于验证权限）
        /// </summary>
        public int UserId { get; set; }
    }
    
    /// <summary>
    /// 删除科目命令处理程序
    /// </summary>
    public class DeleteSubjectCommandHandler : IRequestHandler<DeleteSubjectCommand, bool>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudyPlanRepository _studyPlanRepository;
        private readonly IStudyRecordRepository _studyRecordRepository;
        private readonly IUser2SubjectRepository _user2SubjectRepository;
        
        public DeleteSubjectCommandHandler(
            ISubjectRepository subjectRepository,
            IStudyPlanRepository studyPlanRepository,
            IStudyRecordRepository studyRecordRepository,
            IUser2SubjectRepository user2SubjectRepository)
        {
            _subjectRepository = subjectRepository;
            _studyPlanRepository = studyPlanRepository;
            _studyRecordRepository = studyRecordRepository;
            _user2SubjectRepository = user2SubjectRepository;
        }
        
        public async Task<bool> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
        {
            // 获取科目
            var subject = await _subjectRepository.GetByIdAsync(request.Id);
            
            // 检查科目是否存在
            if (subject == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的科目");
            }
            
            // 检查用户是否与该科目有关联
            var userSubjectRelation = await _user2SubjectRepository.GetByUserIdAndSubjectIdAsync(request.UserId, request.Id);
            if (userSubjectRelation == null)
            {
                throw new ForbiddenException($"您无权删除此科目，没有找到与该科目的关联");
            }
            
            // 检查是否有关联的学习计划
            var relatedPlans = await _studyPlanRepository.GetBySubjectIdAsync(subject.Id);
            var activePlans = relatedPlans.Where(p => !p.IsDeleted && p.UserId == request.UserId).ToList();
            if (activePlans.Any())
            {
                var planIds = string.Join(", ", activePlans.Take(5).Select(p => p.Id));
                var additionalInfo = activePlans.Count > 5 ? $"等{activePlans.Count}个计划" : "";
                throw new BusinessLogicException(
                    $"无法删除科目，该科目关联了学习计划（ID: {planIds}{additionalInfo}），请先删除相关计划", 
                    "SubjectHasRelatedPlans");
            }
            
            // 检查是否有关联的学习记录
            var relatedRecords = await _studyRecordRepository.SelectAllByUserIdAndSubjectIdAsync(request.UserId, subject.Id);
            var activeRecords = relatedRecords.Where(r => !r.IsDeleted).ToList();
            if (activeRecords.Any())
            {
                var recordCount = activeRecords.Count;
                throw new BusinessLogicException(
                    $"无法删除科目，该科目关联了{recordCount}条学习记录，请先删除相关记录", 
                    "SubjectHasRelatedRecords");
            }
            
            // 删除用户与科目的关联关系（而不是删除科目本身）
            _user2SubjectRepository.Delete(userSubjectRelation);
            
            try
            {
                // 保存更改
                await _user2SubjectRepository.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                throw new BusinessLogicException($"删除科目关联时发生错误: {ex.Message}", "DeleteSubjectRelationFailed");
            }
        }
    }
} 