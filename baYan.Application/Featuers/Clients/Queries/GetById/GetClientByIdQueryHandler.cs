using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetById
{
    public class GetClientByIdQueryHandler : IRequestHandler<GetClientByIdQuery, AddClientDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetClientByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<AddClientDto> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Clients.GetAll().Where(e => e.Id == request.Id)
                .Select(e => new AddClientDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Address = e.Address,
                    CreditLimte = e.Creditlimit,
                    IsActive = e.IsActive,
                    AccountId = e.AccountNo,
                    phoneNos = e.Phones.Select(p => new PhoneNoDto
                    {
                        Number = p.Number

                    }).ToList()

                }).FirstOrDefaultAsync(cancellationToken);

            return model!;
        }
    }
}
