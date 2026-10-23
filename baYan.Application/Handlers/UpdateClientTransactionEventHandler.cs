using baYan.Application.Common.Services;
using baYan.Application.Events;
using baYan.Domain.Interfaces;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Handlers
{
    public class UpdateClientTransactionEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<InvoiceCreatedEvent>
        , INotificationHandler<ClientPaymentCreatedEvent>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(InvoiceCreatedEvent notification, CancellationToken cancellationToken)
        {
            if (notification.ClientId.HasValue && notification.Type.HasValue)
            {

                var Type = HelperServices.GetClientTransaction(notification.Type.Value, notification.NetTotal);

                await _unitOfWork.ClientTransactions.AddAsync(new ClienttTransactions
                {
                    ClientId = notification.ClientId.Value,
                    Date = notification.Date,
                    RaferanceNo = notification.InvoiceId,
                    RaferanceType = notification.Type.Value,
                    Credit = Type.Credit,
                    Debit = Type.Debit,
                    Statment = notification.Comment
                });

                await _unitOfWork.SaveAsync();
            }


        }

        public async Task Handle(ClientPaymentCreatedEvent notification, CancellationToken cancellationToken)
        {

            var Payment = await _unitOfWork.Payments.GetAll()
                .Where(e=> e.Id == notification.PaymentId).Select(e=> new
                {
                    e.Amount,
                    e.Date,
                    e.Comment,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if(Payment != null)
            {
                var Type = HelperServices.GetClientTransaction(notification.Type, Payment.Amount);

                await _unitOfWork.ClientTransactions.AddAsync(new ClienttTransactions
                {
                    ClientId = notification.ClientId,
                    Date = Payment.Date,
                    RaferanceNo = notification.PaymentId,
                    RaferanceType = notification.Type,
                    Credit = Type.Credit,
                    Debit = Type.Debit,
                    Statment = Payment.Comment,
                });

                await _unitOfWork.SaveAsync();

            }

        }
    }
}
