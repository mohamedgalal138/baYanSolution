using baYan.Domain.DTO;
using baYan.Domain.Enums;
using MediatR;




namespace baYan.Application.Events
{
    public record PosCreatedEvent
        (int PosId , DateOnly Date , double Total ,int InventoryId , int BranchId , ProductActions Actions , List<InvoiceProductsDetailsDto> Detalis , List<RecordPosPaymentsDto>PosPayments , int TreasuryId) 
        : INotification;
   
}
