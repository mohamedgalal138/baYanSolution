using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Commands.DeleteInvoice
{
    public class DeleteInvoiceCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteInvoiceCommand>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;

        public async Task Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _unitofwork.Invoices.GetByIdAsync(request.Id);

            if (invoice != null)
            {
                await _unitofwork.Invoices.Delete(invoice);

            }
            else
            {
                throw new Exception("هذه الفاتورة غير موجودة ..");
            }

        }
    }
}
