using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.Users.Commands;
using WenTime.Application.Users.Queries;
using WenTime.Core.Enums;
using WenTime.Core.Exceptions;

namespace WenTime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize] // 需要认证
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="adminId">管理员ID</param>
        /// <param name="userType">用户类型过滤</param>
        /// <param name="status">用户状态过滤</param>
        /// <param name="keyword">关键词搜索</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns>用户列表和总数</returns>
        [HttpGet("users")]
        public async Task<ActionResult> GetUserList(
            int adminId, 
            [FromQuery] string? userType = null,
            [FromQuery] string? status = null,
            [FromQuery] string? keyword = null,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = new GetUserListQuery
                {
                    AdminId = adminId,
                    UserType = userType,
                    Status = status,
                    Keyword = keyword,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };
                
                var (users, totalCount) = await _mediator.Send(query);
                
                return Ok(new
                {
                    Total = totalCount,
                    Items = users,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                });
            }
            catch (ForbiddenException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        
        /// <summary>
        /// 获取用户详情
        /// </summary>
        /// <param name="adminId">管理员ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>用户详情</returns>
        [HttpGet("users/{userId}")]
        public async Task<ActionResult<UserBean>> GetUserDetail(int adminId, int userId)
        {
            try
            {
                // 验证管理员权限
                var user = await _mediator.Send(new GetUserByIdQuery() { adminId = adminId, userId = userId });
                
                return Ok(user);
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        
        /// <summary>
        /// 修改用户状态
        /// </summary>
        /// <param name="command">修改用户状态命令</param>
        /// <returns>更新后的用户信息</returns>
        [HttpPut("users/status")]
        public async Task<ActionResult<UserBean>> UpdateUserStatus(UpdateUserStatusCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ForbiddenException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (BusinessLogicException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        
        /// <summary>
        /// 修改用户类型
        /// </summary>
        /// <param name="command">修改用户类型命令</param>
        /// <returns>更新后的用户信息</returns>
        [HttpPut("users/type")]
        public async Task<ActionResult<UserBean>> UpdateUserType(UpdateUserTypeCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ForbiddenException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        
        /// <summary>
        /// 重置用户数据
        /// </summary>
        /// <param name="command">重置用户数据命令</param>
        /// <returns>操作结果</returns>
        [HttpPost("users/reset-data")]
        public async Task<ActionResult<UserBean>> ResetUserData(ResetUserDataCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (ForbiddenException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (ResourceNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
} 