using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Payments.Queries.GetById
{
    public class GetPaymentByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPaymentByIdQuery, AddPaymentViewModel?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddPaymentViewModel?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetAll().Where(e => e.Id == request.Id)
                .Select(   e => new AddPaymentViewModel()
            {
                    Id = e.Id,
                    Amount = e.Amount,
                    Comment = e.Comment,
                    Date = e.Date,
                    BranchId = e.BranchId,
                    ClientId = e.ClientId,
                    InvoiceId = e.InvoiceId,
                    InvoiceTotal = (e.Invoice.Total + (e.Invoice.Transfer ?? 0) - (e.Invoice.Discount ?? 0)),
                    PaymethodId = e.PaymentMethodId,
                    TreasuryId = e.TreasuryId,
                
            }).FirstOrDefaultAsync();


            return model;

        }
    }
}
