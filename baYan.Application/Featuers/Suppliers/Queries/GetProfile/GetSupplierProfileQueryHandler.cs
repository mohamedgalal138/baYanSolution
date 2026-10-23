using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetProfile
{
    public class GetSupplierProfileQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierProfileQuery , Profile>
    {
        private readonly IUnitOfWork _UnitOfWork = unitOfWork;

        public async Task<Profile> Handle(GetSupplierProfileQuery request, CancellationToken cancellationToken)
        {
            var model = await _UnitOfWork.Suppliers.GetAll().Where(e => e.Id == request.Id)
                        .Select(e => new Profile
                        {
                            Id = e.Id,
                            Name = e.Name,
                            InvoiceCount = e.Purchase.Count(),
                            PaymentCount = e.SupplierPayments.Count(),
                            RefundCount = e.Purchase.Select(e=> e.RefundPurchase).Count(),
                            InvoiceAmount = e.Purchase.Sum(e=> e.Total - e.Discount ?? 0),
                            PaymentAmount = e.SupplierPayments.Sum(e=> e.Amount),
                            RefundAmount = e.Refunds.Sum(e=> e.Total),
                            OutStanding = e.Purchase.Sum(e => e.Total - e.Discount ?? 0) - 
                                            (e.SupplierPayments.Sum(e => e.Amount) + e.Refunds.Sum(e=> e.Total))


                        }).FirstOrDefaultAsync();

            return model;
        }
    }
}
