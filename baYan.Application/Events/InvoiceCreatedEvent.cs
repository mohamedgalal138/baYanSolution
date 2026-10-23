using baYan.Domain.DTO;
using baYan.Domain.Enums;
using MediatR;


namespace baYan.Application.Events
{
    public record InvoiceCreatedEvent
        (int InvoiceId, int? ClientId, double NetTotal, int InventoryId,
        List<InvoiceProductsDetailsDto> Details , DateTime Date , ProductActions Actions , AccountTransactionType? Type , string? Comment) 
        : INotification;
}
