using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Queries.GetViewPurchase
{
    public class GetViewPurchaseQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetViewPurchaseQuery , PurchaseViewModel?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PurchaseViewModel?> Handle(GetViewPurchaseQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Purchases.GetAll()
                .Where(e => e.Id == request.Id)
                .Select(p => new PurchaseViewModel
                {
                    Id = p.Id,
                    Date = p.Date,
                    Discount = p.Discount,
                    Notes = p.Comment,
                    PaidAmount = p.SuppliersPayments.Where(e => e.PurchaseId == request.Id).Sum(e => e.Amount),
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name,
                    Total = p.Total,
                    UserId = p.UserId,
                    UserName = p.AppUser.FullName,
                    TotalItems = p.PurchaseDetails.Sum(e => e.Quantity),
                    Details = p.PurchaseDetails.Select(d => new PurchaseDetailsViewModel
                    {
                            Quantity = d.Quantity,
                            Price = d.Price,
                            ProductName = d.Product.Name,
                            ProductCode = d.Product.Code

                    }).ToList()

                }).FirstOrDefaultAsync();

            return model;
        }
    }
}
