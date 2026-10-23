using baYan.Application.Common.Services;
using baYan.Application.Events;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models.ReadModels;
using MediatR;


namespace baYan.Application.Handlers
{
    public class AddProductLogHandler(IUnitOfWork unitOfWork) : INotificationHandler<InvoiceCreatedEvent> 
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(InvoiceCreatedEvent notification, CancellationToken cancellationToken)
        {

            int quantity = HelperServices.GetInventoryQuantitySign(notification.Actions);


            foreach (var item in notification.Details)
            {

                await _unitOfWork.ProductLogs.AddAsync(new ProductsLog
                {
                    ProductId = item.ProductId,
                    Date = notification.Date,
                    InventoryId = notification.InventoryId,
                    QuantityChanged =(quantity * item.Quantity),
                    RaferanceNo = notification.InvoiceId,
                    Action =notification.Actions,
                });


            }


            await _unitOfWork.SaveAsync();
        }
    }
}
