using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Commands.DeletePayment
{
    public class DeletePaymentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeletePaymentCommand , string>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<string> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.SuppliersPayments.GetAll().FirstOrDefaultAsync(e=> e.Id == request.Id);

            if(model == null)
            {
                return "حدث خطا ما لايمكن العصور على عملية الدفع";
            }

            await _unitOfWork.SuppliersPayments.Delete(model);

            return "تم حذف عمليه الدفع بنجاح";
        }
    }
}
