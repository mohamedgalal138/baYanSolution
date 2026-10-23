using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.Commands.DeleteRefund
{
    public class DeleteRefundCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteRefundCommand , string>
    {
        private IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<string> Handle(DeleteRefundCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Refunds.GetByIdAsync(request.Id);
            if(model == null)
            {
                return $"{request.Id} حدث خطا ما لم يتم العثور على  المرتجع رقم  ";
            }

            await _unitOfWork.Refunds.Delete(model);

            return "تم حذف المرتجع بنجاح";
        }
    }
}
