using baYan.Application.Common.Interfaces;
using baYan.Application.Events;
using baYan.Domain.DTO;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;


namespace baYan.Application.Featuers.Invoices.Commands.AddInvoice
{
    public class AddInvoiceCommandHnadler(IUnitOfWork unitOfWork , IBackgroundEventPublisher publisher) : IRequestHandler<AddInvoiceCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IBackgroundEventPublisher _publisher = publisher;

        public async Task<int> Handle(AddInvoiceCommand request, CancellationToken cancellationToken)
        {

            Invoice inv = new Invoice()
            {
                ClientId = request.Dto.ClientId,
                Date = request.Dto.Date,
                Total = (double)request.Dto.TotalAmount,
                Discount = (double?)request.Dto.Discount,
                Transfer = (double?)request.Dto.Transfer,
                UserId = request.Dto.UserId,
                BranchId = request.Dto.Branch.Id,
                InventoryId = request.Dto.Inventory.Id
            };

            var list = new List<InvoiceProductsDetailsDto>();

            try
            {
                var model = await _unitOfWork.Invoices.AddAsync(inv);

                await _unitOfWork.SaveAsync();

                foreach (var item in request.Dto.Products)
                {

                    await _unitOfWork.InvoiceDetails.AddAsync(new InvoiceDetails
                    {
                        InvoiceId = model.Id,
                        ProductId = item.ProductId,
                        Price = item.Price,
                        Quantity = item.Quantity,
                    });

                    list.Add(new InvoiceProductsDetailsDto( item.ProductId, item.Quantity));
                       
                }

                await _unitOfWork.SaveAsync();

                var NetTotal = inv.Total + (inv.Transfer ?? 0) - (inv.Discount ?? 0);

                 _publisher.PublishBackground(new InvoiceCreatedEvent(model.Id, model.ClientId, NetTotal, model.InventoryId
                    , list , model.Date , ProductActions.فاتورة_بيع , AccountTransactionType.فاتورة , inv.Comment));
            }
            catch (Exception ex)
            {
                return 0;
            }

            return inv.Id;

        }
    }
}
