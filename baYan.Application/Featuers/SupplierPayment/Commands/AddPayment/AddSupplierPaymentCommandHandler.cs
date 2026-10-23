using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Commands.AddPayment
{
    public class AddSupplierPaymentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddSupplierPaymentCommand ,(bool, int)>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<(bool , int)> Handle(AddSupplierPaymentCommand request, CancellationToken cancellationToken)
        {
            if(request._Model.Amount <= 0)
            {
                throw new Exception("يجب ادخال المبلغ صحيح ");
            }

            var model = new SupplierPayments
            {
                Amount = request._Model.Amount,
                Date = request._Model.Date.Value,
                SupplierId = request._Model.SupplierId,
                PurchaseId = request._Model.InvoiceId,
                PayMethodId = request._Model.PayMethod.Id,
                TreasureId = request._Model.Treasury.Id,
                Comment = request._Model.Comment,
                UserId = request._Model.UserId
            };
            await _unitOfWork.SuppliersPayments.AddAsync(model);

            await _unitOfWork.SaveAsync();

            return (true , model.Id);
        }
    }
}
