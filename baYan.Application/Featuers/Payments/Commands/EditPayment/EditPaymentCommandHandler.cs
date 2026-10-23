using baYan.Domain.Interfaces;
using MediatR;

namespace baYan.Application.Featuers.Payments.Commands.EditPayment
{
    public class EditPaymentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditPaymentCommand , int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(EditPaymentCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetByIdAsync(request.model.Id);

            if (model == null) return 0;

            model.Amount = request.model.Amount;
            model.Date = request.model.Date;
            model.Comment = request.model.Comment;
            model.BranchId = request.model.BranchId;
            model.PaymentMethodId = request.model.PaymethodId;
            model.TreasuryId = request.model.TreasuryId;
            model.InvoiceId = request.model.InvoiceId;

            await _unitOfWork.SaveAsync();
            

            return model.Id;


        }
    }
}
