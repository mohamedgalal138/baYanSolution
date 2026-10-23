using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Commands.EditTreasury
{
    public class EditTreasuryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditTreasuryCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
        public async Task<bool> Handle(EditTreasuryCommand request, CancellationToken cancellationToken)
        {

            var model = await _unitOfWork.Treasuries.GetByIdAsync(request.dto.Id);
            if(model == null)
            {
                return false;
            }
            model.Name = request.dto.Name;
            model.AccountId = request.dto.SelectedAccount.Id;
            await _unitOfWork.SaveAsync();
            return true;

        }
    }
}
