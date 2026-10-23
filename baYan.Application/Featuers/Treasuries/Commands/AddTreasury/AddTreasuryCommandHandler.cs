using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Commands.AddTreasury
{
    public class AddTreasuryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddTreasuryCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
        public async Task<bool> Handle(AddTreasuryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.Treasuries.AddAsync(new Domain.Models.Treasury
                {
                    Name = request.Dto.Name,
                    AccountId = request.Dto.SelectedAccount.Id 

                });
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

                return false;
            }
            
            return true;


        }
    }
}
