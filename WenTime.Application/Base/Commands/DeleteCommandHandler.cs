using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.Users.Commands;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Application.Base.Commands
{
    public class DeleteCommandHandler<T> : IRequestHandler<DeleteCommand, bool>
        where T : BaseEntity
    {
        private readonly IBaseRepository<T> _repository;
        private readonly IMapper _mapper;
        public DeleteCommandHandler(IBaseRepository<T> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<T>(request);
            model.Created = DateTime.Now;
            model.Updated = DateTime.Now;
            model.IsDeleted = true;
            _repository.Update(model);
            return true;
        }
    }
}
