using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users.Commands
{
    public record UpdateUserCommand(int id, string userName, string? avatarUrl, int? DailyStudyGoal, DateTime? ExamDate) :IRequest<UserBean>;
}
