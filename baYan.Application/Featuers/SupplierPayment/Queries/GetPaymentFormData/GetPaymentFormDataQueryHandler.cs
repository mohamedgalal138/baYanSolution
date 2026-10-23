using baYan.Application.Featuers.SupplierPayment.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Queries.GetPaymentFormData
{
    public class GetPaymentFormDataQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPaymentFormDataQuery , AddSupplierPaymentDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddSupplierPaymentDTO> Handle(GetPaymentFormDataQuery request, CancellationToken cancellationToken)
        {
            var model = new AddSupplierPaymentDTO
            {
                SupplierId = request.supplierid,
            };

            if (request.invoiceid.HasValue)
            {
                model.InvoiceTotal = await _unitOfWork.Purchases.GetAll()
                .Where(e => e.Id == request.invoiceid.Value)
                .SumAsync(p => (p.Total - ( p.Discount ?? 0)) - p.SuppliersPayments.Sum(e => e.Amount));
            }

            return model;
        }
    }
}
