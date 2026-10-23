using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Commands.EditAccount
{
    public class EditAccountCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditAccountCommand>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task Handle(EditAccountCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Accounts.GetByIdAsync(request.Dto.Id);
            if(model != null)
            {
                model.Name = request.Dto.Name;
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
