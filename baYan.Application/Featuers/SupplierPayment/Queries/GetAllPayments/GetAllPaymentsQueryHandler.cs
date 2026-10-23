using baYan.Application.Common.Interfaces;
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

namespace baYan.Application.Featuers.SupplierPayment.Queries.GetById
{
    public class GetAllPaymentsQueryHandler(IUnitOfWork unitOfWork , IPagenationService<PaymentDTO> service) : IRequestHandler<GetAllPaymentQuery , PageResultResponse<PaymentDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<PaymentDTO> _service = service;

        public async Task<PageResultResponse<PaymentDTO>> Handle(GetAllPaymentQuery request, CancellationToken cancellationToken)
        {
            var model = _unitOfWork.SuppliersPayments.GetAll()
                .OrderByDescending(e=> e.Date)
                .Select(p=> new PaymentDTO
            {
                Id = p.Id,
                Amount = p.Amount,
                Date = p.Date,
                SupplierId = p.SupplierId,
                InvoiceId = p.PurchaseId,
                SupplierName = p.Supplier.Name,
            }).AsNoTracking().AsQueryable();

            if(request.InvoiceId.HasValue)
                model = model.Where(e=> e.InvoiceId == request.InvoiceId);

            if(request.PaymentId.HasValue)
                model = model.Where(e=> e.Id == request.PaymentId);

            if(request.Date.HasValue)
                model = model.Where(e => e.Date == request.Date);
            

            if (request.SupplierId.HasValue)
                model = model.Where(e => e.SupplierId == request.SupplierId);

            var Pagenation = await _service.Pagenation(model, 1, 25);

            return new PageResultResponse<PaymentDTO> {
                model = model,
                Page = 1,
                PageSize = 25,
                ModelCount = await model.CountAsync()
            };

        }
    }
}
