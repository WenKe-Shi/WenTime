using MediatR;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Application.StudyRecords.Commands
{
    /// <summary>
    /// 删除学习记录命令
    /// </summary>
    public class DeleteStudyRecordCommand : IRequest<bool>
    {
        /// <summary>
        /// 学习记录ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 用户ID（用于验证权限）
        /// </summary>
        public int UserId { get; set; }
    }
    
    /// <summary>
    /// 删除学习记录命令处理程序
    /// </summary>
    public class DeleteStudyRecordCommandHandler : IRequestHandler<DeleteStudyRecordCommand, bool>
    {
        private readonly IStudyRecordRepository _studyRecordRepository;
        
        public DeleteStudyRecordCommandHandler(IStudyRecordRepository studyRecordRepository)
        {
            _studyRecordRepository = studyRecordRepository;
        }
        
        public async Task<bool> Handle(DeleteStudyRecordCommand request, CancellationToken cancellationToken)
        {
            // 获取学习记录
            var record = await _studyRecordRepository.GetByIdAsync(request.Id);
            
            // 检查记录是否存在
            if (record == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的学习记录");
            }
            
            // 检查是否已被删除
            if (record.IsDeleted)
            {
                throw new BusinessLogicException($"学习记录(ID: {request.Id})已被删除", "RecordAlreadyDeleted");
            }
            
            // 检查是否有权限删除（只能删除自己的记录）
            if (record.UserId != request.UserId)
            {
                throw new ForbiddenException($"您无权删除此学习记录，只能删除自己的记录");
            }
            
            // 标记为删除
            record.IsDeleted = true;
            
            // 更新记录
            _studyRecordRepository.Update(record);
            
            try
            {
                // 保存更改
                await _studyRecordRepository.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                throw new BusinessLogicException($"删除学习记录时发生错误: {ex.Message}", "DeleteRecordFailed");
            }
        }
    }
} 