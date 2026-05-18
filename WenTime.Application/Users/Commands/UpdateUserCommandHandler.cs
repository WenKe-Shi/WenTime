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

namespace WenTime.Application.Users.Commands
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserBean>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        public UpdateUserCommandHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<UserBean> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var dao = await _repository.GetByIdAsync(request.id);
            if(dao == null)
            {
                throw new ResourceNotFoundException($"找不到ID为{request.id}的用户");
            }
            dao.AvatarUrl = string.IsNullOrEmpty(request.avatarUrl) ? dao.AvatarUrl : request.avatarUrl;
            dao.DailyStudyGoal = request.DailyStudyGoal.HasValue ? request.DailyStudyGoal.Value : dao.DailyStudyGoal;
            dao.ExamDate = request.ExamDate.HasValue ? request.ExamDate.Value : dao.ExamDate;
            dao.IsDeleted = false;
            dao.Updated = DateTime.Now;
            _repository.Update(dao);
            await _repository.SaveChangesAsync();

            var bean = _mapper.Map<UserBean>(dao);
            return bean;
        }
    }
}
