using baYan.Application.Featuers.CashClients.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.CashClients.Queries.GetClientbySearch
{
    public class GetCashClientbySearchQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCashClientbySearchQuery, List<CashClientDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<CashClientDto>> Handle(GetCashClientbySearchQuery request, CancellationToken cancellationToken)
        {
            var search = request.SearchQuery.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            var Clients = await _unitOfWork.CashClients.GetAll()
                 .Where(c => search.All(s => c.Name.Contains(s) || (c.PhoneNumber != null && c.PhoneNumber.Contains(s))))
                .Select(c => new CashClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.PhoneNumber
                }).ToListAsync(cancellationToken);

            return Clients;
        }
    }
}
