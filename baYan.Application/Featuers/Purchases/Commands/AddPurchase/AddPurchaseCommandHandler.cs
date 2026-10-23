using baYan.Application.Events;
using baYan.Domain.DTO;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.AddPurchase
{
    public class AddPurchaseCommandHandler(IUnitOfWork unitOfWork , IMediator mediator) : IRequestHandler<AddPurchaseCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMediator  _mediator = mediator;

        public async Task<int> Handle(AddPurchaseCommand request, CancellationToken cancellationToken)
        {
            if(request.purchase.Products == null || !request.purchase.Products.Any())
            {
                throw new ArgumentException("At least one product must be included in the purchase.");
            }

            List<InvoiceProductsDetailsDto> list = new(); 

            Purchase purchase = new()
            {
                Date = request.purchase.Date,
                SupplierId = request.purchase.SupplierId,
                Total = (double)request.purchase.TotalAmount,
                Discount = (double?)request.purchase.Discount,
                Comment = request.purchase.Notes,
                UserId = request.purchase.UserId,
                BranchId = request.purchase.Branch.Id,
                InventoryId = request.purchase.Inventory.Id

            };

            try
            {
                await _unitOfWork.Purchases.AddAsync(purchase);

                await _unitOfWork.SaveAsync();

                var ProductsId = request.purchase.Products.Select(p => p.ProductId).ToList();

                var products = await _unitOfWork.Products.GetAll().Where(e => ProductsId.Contains(e.Id)).ToDictionaryAsync(e => e.Id);


                foreach (var p in request.purchase.Products)
                {
                    if(products.TryGetValue(p.ProductId, out var product))
                    product.PurchasePrice = p.Price;

                    list.Add(new InvoiceProductsDetailsDto( p.ProductId , p.Quantity));

                    PurchaseDetails purchaseDetails = new()
                    {
                        PurchaseId = purchase.Id,
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        Price = (double)p.Price,
                    };
                    await _unitOfWork.PurchaseDetails.AddAsync(purchaseDetails);

                }

                await _unitOfWork.SaveAsync();

                await _mediator.Publish
                    (new InvoiceCreatedEvent(purchase.Id, purchase.SupplierId, purchase.Total, purchase.InventoryId, list,
                    purchase.Date, ProductActions.فاتوره_شراء , null , purchase.Comment));
            }
            catch (Exception ex) 
            {
                return 0;
            }


            return purchase.Id;
        }
    }
}
