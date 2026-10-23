using baYan.Application.Featuers.Purchases.Commands.AddPurchase;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InvoiceProductViewModel = baYan.Application.Featuers.Purchases.Commands.AddPurchase.InvoiceProductViewModel;

namespace baYan.Application.Featuers.Purchases.Queries.GetPurchasebyId
{
    public class GetPurchaseQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPurchaseQuery, AddPurchaseDto?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddPurchaseDto?> Handle(GetPurchaseQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Purchases.GetAll().Where(e => e.Id == request.id)
                .Select(p => new AddPurchaseDto()
                {

                    Id = p.Id,
                    UserId = p.UserId,
                    Date = p.Date,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name,
                    TotalAmount = (decimal)p.Total,
                    Notes = p.Comment,
                    Discount = (decimal?)p.Discount,
                    Inventory = new LookUpDTO { Id = p.InventoryId , Name = p.Inventory.Name},
                    Branch = new LookUpDTO { Id = p.BranchId , Name = p.Branch.Name},
                    Products = p.PurchaseDetails.Select(d => new InvoiceProductViewModel()
                    {
                        Id = d.Id,
                        ProductId = d.ProductId,
                        ProductName = d.Product.Name,
                        Quantity = d.Quantity,
                        Price = (decimal)d.Price,
                        ProductCode = d.Product.Code
                    
                    }).ToList()

                }).FirstOrDefaultAsync();

            return model;
        }
    }
}
