using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Core.Auth;

namespace WenTime.Application.WeChatLogin
{
    public record WeChatLoginCommand(string code, string username, string avatarurl):IRequest<WeChatLoginResultBean>;
}
