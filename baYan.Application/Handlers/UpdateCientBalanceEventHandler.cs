using baYan.Application.Common.Services;
using baYan.Application.Events;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Handlers
{
    public class UpdateCientBalanceEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<InvoiceCreatedEvent>
        , INotificationHandler<ClientPaymentCreatedEvent>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(InvoiceCreatedEvent notification, CancellationToken cancellationToken)
        {
            if(notification.ClientId.HasValue && notification.Type.HasValue)
            {

                var sign = HelperServices.GetClientBalanceSign(notification.Type.Value);

                await _unitOfWork.Clients.GetAll()
                    .Where(e=> e.Id == notification.ClientId)
                    .ExecuteUpdateAsync(e=> e.SetProperty(c=> c.Balance ,c => c.Balance +(sign * notification.NetTotal)), cancellationToken);

            }
        }

        public async Task Handle(ClientPaymentCreatedEvent notification, CancellationToken cancellationToken)
        {
            var sign = HelperServices.GetClientBalanceSign(notification.Type);

            var Amount = await _unitOfWork.Payments.GetAll()
             .Where(e => e.Id == notification.PaymentId).Select(e => e.Amount).FirstOrDefaultAsync(cancellationToken);

            await _unitOfWork.Clients.GetAll()
                 .Where(e => e.Id == notification.ClientId)
             .ExecuteUpdateAsync(s => s.SetProperty(c => c.Balance, c => c.Balance + (sign * Amount)), cancellationToken);

        }

    }
}
