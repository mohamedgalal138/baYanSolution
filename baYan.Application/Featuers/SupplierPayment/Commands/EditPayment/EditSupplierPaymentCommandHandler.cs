using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Commands.EditPayment
{
    public class EditSupplierPaymentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditSupplierPaymentCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(EditSupplierPaymentCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.SuppliersPayments.GetByIdAsync(request._model.Id);
            if (model == null)
            {
                throw new Exception("حدث خطا ما لم يوجد عملية دفع بهذا الرقم");
            }
            model.SupplierId = request._model.SupplierId;
            model.PurchaseId = request._model.InvoiceId;
            model.Amount = request._model.Amount;
            model.Comment = request._model.Comment;
            model.Date = request._model.Date.Value;
            model.PayMethodId = request._model.PayMethod.Id;
            model.TreasureId = request._model.Treasury.Id;

            await _unitOfWork.SaveAsync();

            return model.Id;
        }
    }
}
