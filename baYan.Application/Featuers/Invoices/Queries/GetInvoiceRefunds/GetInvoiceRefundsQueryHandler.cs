using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoiceRefunds
{
    public class GetInvoiceRefundsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInvoiceRefundsQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetInvoiceRefundsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Refunds.GetAll().Where(r => r.InvoiceId == request.Id)
                                            .Select(r => new
                                            {
                                                id = r.Id,
                                                date = r.Date,
                                                total = r.Total,

                                            }).ToListAsync();
            return model;
        }
    }
}
