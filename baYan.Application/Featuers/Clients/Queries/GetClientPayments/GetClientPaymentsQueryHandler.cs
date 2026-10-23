using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientPayments
{
    public class GetClientPaymentsQueryHandler : IRequestHandler<GetClientPaymentsQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetClientPaymentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<object> Handle(GetClientPaymentsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetAll().Where(e => e.ClientId == request.Id && !e.bySystem)
                            .Select(e=> new
                            {
                                PaymentDate = e.Date,
                                Id = e.Id,
                                amount = e.Amount,
                                type = e.PaymentMethod.Name,
                                invoiceid = e.InvoiceId ?? 0
                            }).ToListAsync();
            return model;
        }
    }
}
