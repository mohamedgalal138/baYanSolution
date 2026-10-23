using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.Queries.GetById
{
    public class GetSalesRefundQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSalesRefundQuery , RefundViewModel?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<RefundViewModel?> Handle(GetSalesRefundQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Refunds.GetAll().Where(e => e.Id == request.Id)
                .Select(r => new RefundViewModel
            {
                Id = r.Id,
                ClientId = r.ClientId,
                ClientName = r.Client.Name,
                Date = r.Date,
                InvoiceId = r.InvoiceId,
                InvoiceDate = r.Invoice.Date,
                Total = r.Total,
                TotalQuantity = r.RefundDetalis.Sum(e => e.Quantity),
                Details = r.RefundDetalis.Select(d => new RefundDetelisesViewModel
                {
                    ProductCode = d.Product.Code,
                    ProductName = d.Product.Name,
                    Quantity = d.Quantity,
                    Price = d.Price,
                }).ToList()

            }).SingleOrDefaultAsync();


            return model!;
        }
    }
}
