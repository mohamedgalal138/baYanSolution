using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Commands.DeletePayment
{
    public class DeletePaymentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeletePaymentCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<string> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Payments.GetByIdAsync(request.Id);
            var Ruslt = await _unitOfWork.Payments.Delete(model);

            return Ruslt; 
        }
    }
}
