using baYan.Application.Featuers.Accounts.DTOs;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Queries.GetbyId
{
    public class GetAccountByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAccountByIdQuery, AddAccountDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddAccountDto> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Accounts.GetAll().Where(e => e.ID == request.Id)
                .Select(a => new AddAccountDto
                {
                    Code = a.Code,
                    Name = a.Name,
                    AccountType = a.AccountType,
                    ParentId = a.ParentId.Value,
                    IsMainAccount = Convert.ToInt16( a.IsMainAccount),
                    ParentAcount = a.Parent.Name,
                    Id = a.ID,
                    GrandAcount = a.Parent.Parent.Name,
                    MainAcount = a.Parent.Parent.Parent.Name,
                  
                }).FirstOrDefaultAsync();

            return account;
        }
    }
}
