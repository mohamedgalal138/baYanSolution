using baYan.Application.Events;
using baYan.Domain.DTO;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;


namespace baYan.Application.Featuers.POS.Commands.AddNew
{
    public class AddNewPosCommandHandler(IUnitOfWork unitOfWork , IMediator mediator) : IRequestHandler<AddNewPosCommand ,( bool , int)>
    {
        private readonly IUnitOfWork _UnitOfWork = unitOfWork;

        private readonly IMediator _Mediator = mediator;

        public async Task<(bool , int)> Handle(AddNewPosCommand request, CancellationToken cancellationToken)
        {
            var model = new Pos
            {
                BranchId = request.PosDto.Branch.Id,
                InventoryId = request.PosDto.Inventory.Id,
                Total = request.PosDto.Total,
                ClientId = request.PosDto.ClientId,
                UserId = request.PosDto.UserId,
                Comment = request.PosDto.Comment,
                Discount = request.PosDto.Discount,
                Transfer = request.PosDto.Transfer,
            };

            var list = new List<InvoiceProductsDetailsDto>();

            var Payments = new List<RecordPosPaymentsDto>();

            var TreasuryId = request.PosDto.Treasury.Id;

            var Date = DateOnly.FromDateTime(DateTime.Now);

            Payments = request.PosDto.Payments.Select(e => new RecordPosPaymentsDto(e.PayMethod.Id , e.Amount)).ToList();

            try
            {
                await _UnitOfWork.Pos.AddAsync(model);

                await _UnitOfWork.SaveAsync();

                foreach (var p in request.PosDto.Items)
                {
                    list.Add(new InvoiceProductsDetailsDto(p.ProductId, p.Quantity));

                    await _UnitOfWork.PosDetails.AddAsync(new PosDetails
                    {
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        Price = (double)p.Price,
                        PosId = model.Id,
                        Discount = p.Discount
                    });
                }

                await _Mediator.Publish(new InvoiceCreatedEvent(model.Id, null, model.Total, model.InventoryId, 
                    list, DateTime.Now, ProductActions.نقاط_البيع , null , model.Comment));

                foreach(var p in request.PosDto.Payments)
                {
                    await _UnitOfWork.PosPayments.AddAsync(new PosPayment
                    {
                        Amount = p.Amount,
                        Comment = p.Comment,
                        PayMethodId = p.PayMethod.Id,
                        PosId = model.Id,
                        TreasuryId = request.PosDto.Treasury.Id
                    });

                    await _Mediator.Publish(new TreasuryTransactionCreatedEvent
                        (p.Amount , DateTime.Now , model.Id , p.PayMethod.Id , p.Comment , TreasuryId , TreasuryTransactionType.مبيعات_كاشير));
                }

                await _UnitOfWork.SaveAsync();


                
            }catch(Exception ex)
            {
                return (false, 0);
            }



            return (true , model.Id);
        }
    }
}
