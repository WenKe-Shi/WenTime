using MediatR;
using WenTime.Application.DTOS;

namespace WenTime.Application.Users.Queries
{
    public record GetByIdQuery(int Id) : IRequest<UserBean>;
}
