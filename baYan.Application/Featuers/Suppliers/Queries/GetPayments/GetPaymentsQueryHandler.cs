using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetPayments
{
    public class GetPaymentsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPaymentsQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
        {
            var payments = await _unitOfWork.SuppliersPayments.GetAll().Where(e=> e.SupplierId == request.Id)
                                .OrderByDescending(e=> e.Date)
                                .Select(e => new {
                                    date = e.Date.ToString("yyyy-MM-dd"),
                                    id = e.Id ,
                                    amount = e.Amount ,
                                    type =  e.PaymentMethod.Name,
                                    comment = e.Comment
                                }).ToListAsync();


            return payments;
        }
    }
}
