using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetRefunds
{
    public class GetClientRefundsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetClientRefundsQuery , object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetClientRefundsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Refunds.GetAll().Where(r => r.ClientId == request.Id)
                                .Select(r => new
                                {
                                    id = r.Id,
                                    date = r.Date,
                                    invoiceid = r.InvoiceId,
                                    total = r.Total
                                }).ToListAsync();

            return model;
        }
    }
}
