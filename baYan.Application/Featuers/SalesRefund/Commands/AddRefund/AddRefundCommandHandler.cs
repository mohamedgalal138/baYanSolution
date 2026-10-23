using baYan.Application.Events;
using baYan.Domain.DTO;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.Commands.AddRefund
{
    public class AddRefundCommandHandler(IUnitOfWork unitOfWork , IMediator mediator) : IRequestHandler<AddRefundCommand , int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMediator _mediator = mediator;

        public async Task<int> Handle(AddRefundCommand request, CancellationToken cancellationToken)
        {
            Refund newRefund = new()
            {
                ClientId = request.Refund.ClientId,
                InvoiceId = request.Refund.InvoiceId,
                Date = request.Refund.Date,
                Total = request.Refund.Total,
                UserId = request.Refund.UserId,
                BranchId = request.Refund.BranchId,
                Comment = request.Refund.Comment,
            };

            var InventoryId = await _unitOfWork.Invoices.GetAll().Where(e=> e.Id == newRefund.InvoiceId).Select(e=> e.InventoryId).FirstOrDefaultAsync();

            var list = new List<InvoiceProductsDetailsDto>();

            try
            {
                await _unitOfWork.Refunds.AddAsync(newRefund);

                await _unitOfWork.SaveAsync();

                foreach (var item in request.Refund.Products)
                {
                    list.Add(new InvoiceProductsDetailsDto(item.ProductId, item.Quantity));

                    await _unitOfWork.RefundDetalis.AddAsync(new RefundDetelis
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        RefundId = newRefund.Id

                    });
                }

                await _mediator.Publish(new InvoiceCreatedEvent(newRefund.Id, newRefund.ClientId, newRefund.Total, 
                    InventoryId, list, newRefund.Date, ProductActions.مرتجع_بيع , AccountTransactionType.مرتجع , newRefund.Comment));

                await _unitOfWork.SaveAsync();
            }catch (Exception ex)
            {
                return 0;
            }

            return newRefund.Id;
        }
    }
}
