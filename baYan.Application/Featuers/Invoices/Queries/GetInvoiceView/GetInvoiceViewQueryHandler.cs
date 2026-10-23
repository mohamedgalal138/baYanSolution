using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoiceView
{
    public class GetInvoiceViewQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInvoiceViewQuery , InvoiceViewModel?>
    {
        private readonly IUnitOfWork _UnitOfWork = unitOfWork;

        public async Task<InvoiceViewModel?> Handle(GetInvoiceViewQuery request, CancellationToken cancellationToken)
        {
            var model = await _UnitOfWork.Invoices.GetAll().Where(e => e.Id == request.Id)
                    .Select(i => new InvoiceViewModel
                {
                    InvoiceId = i.Id,
                    ClientId = i.ClientId,
                    ClientName = i.Client.Name,
                    Date = i.Date,
                    Discount = i.Discount,
                    Transfer = i.Transfer,
                    Total = i.Total,
                    PaidAmount = i.Payments.Sum(e=> e.Amount),
                    RefundAmount = i.refunds.Sum(e=> e.Total),
                    Products = i.InvoiceDetails.Select(e=> new InvoiceProductViewModel
                    {
                        Id = e.Id,
                        ProductId = e.ProductId,
                        Price = e.Price,
                        Quantity = e.Quantity,
                        ProductName = e.Product.Name,
                        ProductCode = e.Product.Code,
                    }).ToList()
                }).FirstOrDefaultAsync(cancellationToken);

            return model!;
        }
    }
}
