using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Queries.GetById
{
    public class GetTreasuryQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetTreasuryQuery,AddTreasuryDto?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddTreasuryDto?> Handle(GetTreasuryQuery request, CancellationToken cancellationToken)
        {

            var model = await _unitOfWork.Treasuries.GetAll().Include(e=> e.Account)
                .FirstOrDefaultAsync(e=> e.Id == request.Id);

            if (model == null) return null;

            var Treasury = new AddTreasuryDto
            {
                Id = model.Id,
                Name = model.Name,
                SelectedAccount = new AccountLookUp
                {
                    Id = model.Account.ID,
                    Name = model.Account.Name,
                    Code = model.Account.Code
                }
            };
            return Treasury;
        }
    }
}
