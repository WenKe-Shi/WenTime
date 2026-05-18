using MediatR;
using System.Threading;
using System.Threading.Tasks;
using WenTime.Core.Exceptions;
using WenTime.Core.Interfaces;

namespace WenTime.Application.StudyPlans.Commands
{
    /// <summary>
    /// 删除学习计划命令
    /// </summary>
    public class DeleteStudyPlanCommand : IRequest<bool>
    {
        /// <summary>
        /// 学习计划ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 用户ID（用于验证权限）
        /// </summary>
        public int UserId { get; set; }
    }
    
    /// <summary>
    /// 删除学习计划命令处理程序
    /// </summary>
    public class DeleteStudyPlanCommandHandler : IRequestHandler<DeleteStudyPlanCommand, bool>
    {
        private readonly IStudyPlanRepository _studyPlanRepository;
        
        public DeleteStudyPlanCommandHandler(IStudyPlanRepository studyPlanRepository)
        {
            _studyPlanRepository = studyPlanRepository;
        }
        
        public async Task<bool> Handle(DeleteStudyPlanCommand request, CancellationToken cancellationToken)
        {
            // 获取学习计划
            var plan = await _studyPlanRepository.GetByIdAsync(request.Id);
            
            // 检查计划是否存在
            if (plan == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.Id}的学习计划");
            }
            
            // 检查是否已被删除
            if (plan.IsDeleted)
            {
                throw new BusinessLogicException($"学习计划(ID: {request.Id})已被删除", "PlanAlreadyDeleted");
            }
            
            // 检查是否为默认计划（默认计划不允许删除）
            if (plan.IsDefault)
            {
                throw new BusinessLogicException("默认学习计划不能被删除", "CannotDeleteDefaultPlan");
            }
            
            // 检查是否有权限删除（只能删除自己的计划）
            if (plan.UserId != request.UserId)
            {
                throw new ForbiddenException($"您无权删除此学习计划，只能删除自己的计划");
            }
            
            // 标记为删除
            plan.IsDeleted = true;
            
            // 更新计划
            _studyPlanRepository.Update(plan);
            
            try
            {
                // 保存更改
                await _studyPlanRepository.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                throw new BusinessLogicException($"删除学习计划时发生错误: {ex.Message}", "DeletePlanFailed");
            }
        }
    }
} 