using baYan.Domain.Enums;
using MediatR;

namespace baYan.Application.Events
{
    public record ClientPaymentCreatedEvent(int PaymentId , int ClientId , AccountTransactionType Type ) : INotification;
}
