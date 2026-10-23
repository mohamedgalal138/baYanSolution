using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.DeletePurchase
{
    public class DeletePurchaseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeletePurchaseCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<string> Handle(DeletePurchaseCommand request, CancellationToken cancellationToken)
        {
            var model  = await _unitOfWork.Purchases.GetByIdAsync(request.Id);
            if (model == null)
            {
                return $" {request.Id}حدث خطا ما ... لا توجد الفاتورة رقم ";
            }

            await _unitOfWork.Purchases.Delete(model);

            return "تم مسح الفاتورة بنجاح ";
        }
    }
}
