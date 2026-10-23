using baYan.Application.Common.Services;
using baYan.Application.Events;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Handlers
{
    public class UpdateInventoryProductHandler(IUnitOfWork unitOfWork) 
        : INotificationHandler<InvoiceCreatedEvent> 
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task Handle(InvoiceCreatedEvent notification, CancellationToken cancellationToken)
        {

            var quantity = HelperServices.GetInventoryQuantitySign(notification.Actions);

            var productIds = notification.Details.Select(x => x.ProductId).Distinct().ToList();

            var ProductInv = await _unitOfWork.InventoryProducts.GetAll()
                 .Where(e => productIds.Contains(e.ProductId) && e.InventoryId == notification.InventoryId)
                 .ToDictionaryAsync(e => e.ProductId);



            foreach (var item in notification.Details)
            {

                if (ProductInv.TryGetValue(item.ProductId, out var product))
                {
                    product.Quantity += (quantity * item.Quantity);
                }

                else
                {
                    await _unitOfWork.InventoryProducts.AddAsync(new InventoryProduct
                    {
                        ProductId = item.ProductId,
                        InventoryId = notification.InventoryId,
                        Quantity = (quantity * item.Quantity),
                    });

                }
            }


            await _unitOfWork.SaveAsync();
        }

    }
}
