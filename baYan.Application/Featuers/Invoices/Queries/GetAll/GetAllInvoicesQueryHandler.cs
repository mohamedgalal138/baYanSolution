using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Invoices.DTO;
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

namespace baYan.Application.Featuers.Invoices.Queries.GetAll
{
    public class GetAllInvoicesQueryHandler(IUnitOfWork unitOfWork , IPagenationService<InvoicesDto> service) : IRequestHandler<GetAllInvoicesQuery , PageResultResponse<InvoicesDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<InvoicesDto> _service = service;

        public async Task<PageResultResponse<InvoicesDto>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            var invoicesQuery = _unitOfWork.Invoices.GetAll()
                .OrderByDescending(e=> e.Date).Select(i=> new InvoicesDto
                {
                    Id = i.Id,
                    Branch = i.Branch.Name,
                    CreatedAt = i.CreatedAt,
                    Inventory = i.Inventory.Name,
                    IsAudit = i.isAudit,
                    ClientId = i.ClientId,
                    ClientName = i.Client.Name,
                    Date = i.Date,
                    Total = i.Total - (i.Discount ?? 0) + (i.Transfer ?? 0),
                    OutStanding = (i.Total - (i.Discount ?? 0) + (i.Transfer ?? 0)) - (i.Payments.Sum(p => p.Amount)),
                }).AsQueryable();

            if (request.ClientId.HasValue)
                invoicesQuery = invoicesQuery.Where(i => i.ClientId == request.ClientId);
            
            if (request.InvoiceId.HasValue)
                invoicesQuery = invoicesQuery.Where(i => i.Id == request.InvoiceId.Value);
            
            if (request.Date.HasValue)
                invoicesQuery = invoicesQuery.Where(i => i.Date == request.Date);
            


            var model = await _service.Pagenation(invoicesQuery, 1, 25);


            var result = new PageResultResponse<InvoicesDto>()
            {
                model = model,
                ModelCount = await invoicesQuery.CountAsync(),
                Page = 1,
                PageSize = 25
            };

            return result;
        }
    }
}
