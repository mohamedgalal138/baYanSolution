using baYan.Domain.Enums;
using MediatR;

namespace baYan.Application.Events
{
    public record  TreasuryTransactionCreatedEvent(double Amount, DateTime Date , int RaferanceNo , int PayMethodId , string? Statment , int TreasuryId,
                     TreasuryTransactionType Type) : INotification;
}
