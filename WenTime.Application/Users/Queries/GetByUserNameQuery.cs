using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users.Queries
{
    public record GetByUserNameQuery(string userName):IRequest<UserBean>;
}
