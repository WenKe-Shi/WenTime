using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.Users.Commands
{
    public record CreateCommand(string UserName, string OpenId, string openId) : IRequest<long>;
}
