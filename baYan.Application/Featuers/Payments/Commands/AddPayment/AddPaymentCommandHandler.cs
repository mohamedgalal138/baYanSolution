using baYan.Application.Common.Interfaces;
using baYan.Application.Events;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;

namespace baYan.Application.Featuers.Payments.Commands.AddPayment
{
    public class AddPaymentCommandHandler(IUnitOfWork unitOfWork , IBackgroundEventPublisher publisher ) : IRequestHandler<AddPaymentCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IBackgroundEventPublisher _publisher = publisher;
        public async Task<int> Handle(AddPaymentCommand request, CancellationToken cancellationToken)
        {

            var model = await _unitOfWork.Payments.AddAsync(new Payment
            {
                Amount = request.model.Amount,
                UserId = request.model.UserId,
                BranchId = request.model.BranchId,
                PaymentMethodId = request.model.PaymethodId,
                TreasuryId = request.model.TreasuryId,
                Date = request.model.Date,
                InvoiceId = request.model.InvoiceId,
                ClientId = request.model.ClientId,
                Comment = request.model.Comment
            });

            await _unitOfWork.SaveAsync();

            _publisher.PublishBackground(new ClientPaymentCreatedEvent(model.Id , model.ClientId ,AccountTransactionType.عمليه_دفع));

            return model.Id;
        }
    }
}
