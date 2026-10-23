using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientInvoices
{
    public class GetClientInvoicesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetClientInvoicesQuery,List<ClientInvoicesDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<ClientInvoicesDto>> Handle(GetClientInvoicesQuery request , CancellationToken cancellationToken)
        {

            var model = _unitOfWork.Invoices.GetAll().Where(e => e.ClientId == request.Id)
                            .Select(e => new ClientInvoicesDto
                            {
                                Id = e.Id,
                                Date = e.Date,
                                Total = e.Total - (e.Discount ?? 0) + (e.Transfer ?? 0),
                                OutStanding =
                               (e.Total - (e.Discount ?? 0) + (e.Transfer ?? 0)) - (e.Payments.Sum(e => e.Amount) - e.refunds.Sum(e => e.Total))

                            }).AsQueryable().AsNoTracking();

            if (request.UnPaid)
                model = model.Where(e => e.OutStanding > 0);



            return await model.ToListAsync();

             
        }


    }
}
