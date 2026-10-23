using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.EditPurchase
{
    public class EditPurchaseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditPurchaseCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(EditPurchaseCommand request, CancellationToken cancellationToken)
        {
            var Purchase = await _unitOfWork.Purchases.GetByIdAsync(request.model.Id);
            if(Purchase == null)
            {
                throw new Exception("Purchase Not Found");
            }
            Purchase.Date = request.model.Date;
            Purchase.SupplierId = request.model.SupplierId;
            Purchase.Total = (double)request.model.TotalAmount;
            Purchase.Discount = (double?)request.model.Discount;
            Purchase.Comment = request.model.Notes;

            var Product = await _unitOfWork.PurchaseDetails.GetAll().Where(e => e.PurchaseId == request.model.Id).ToListAsync();
            var Deleted = Product.Where(e => !request.model.Products.Any(x => x.Id == e.Id)).ToList();

            var map = Product.ToDictionary(e => e.Id);
            foreach(var x in Deleted)
            {
               await _unitOfWork.PurchaseDetails.Delete(x);
            }
            
            foreach(var p in request.model.Products)
            {
                if(p.Id != 0 && map.TryGetValue(p.Id , out var x))
                {
                    x.ProductId = p.ProductId;
                    x.Quantity = p.Quantity;
                    x.Price = (double)p.Price;
                }
                else
                {
                    await _unitOfWork.PurchaseDetails.AddAsync(new PurchaseDetails
                    {
                        Price = (double)p.Price,
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        PurchaseId = request.model.Id,
                    });
                }
            }

            await _unitOfWork.SaveAsync();

            return Purchase.Id;
        }
    }
}
