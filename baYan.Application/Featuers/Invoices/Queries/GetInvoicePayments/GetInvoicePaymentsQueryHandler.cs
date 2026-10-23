using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoicePayments
{
    public class GetInvoicePaymentsQueryHandler ( IUnitOfWork unitOfWork) : IRequestHandler<GetInvoicePaymentsQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork  = unitOfWork;

        public async Task<object> Handle(GetInvoicePaymentsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetAll().Where(p => p.InvoiceId == request.Id).OrderByDescending(d=> d.Date)
                                        .Select(p => new
                                        {
                                            id = p.Id,
                                            date = p.Date,
                                            total = p.Amount,
                                            type = p.PaymentMethod.Name,

                                        }).ToListAsync();

            return model;
        }
    }
}
