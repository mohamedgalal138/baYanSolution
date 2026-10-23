using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Payments.DTOs;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.GetAll
{
    public class GetAllPaymentsQueryHandler(IUnitOfWork unitOfWork , IPagenationService<ClientPaymentsDto> service) : IRequestHandler<GetAllPaymentsQuery, PageResultResponse<ClientPaymentsDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<ClientPaymentsDto> _service = service;
        public async Task<PageResultResponse<ClientPaymentsDto>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
        {
            var Payments = _unitOfWork.Payments.GetAll();

            if (request.InvoiceId.HasValue)
                Payments = Payments.Where(e => e.InvoiceId == request.InvoiceId);

            if(request.ClientId.HasValue)
                Payments = Payments.Where(e=> e.ClientId == request.ClientId);

            if(request.PaymentId.HasValue)
                Payments = Payments.Where(e=> e.Id == request.PaymentId);

            if (request.Date.HasValue)
            {
                Payments = Payments.Where(e=> e.Date == request.Date.Value);
            }

             var Paymentdto =  Payments.OrderByDescending(e => e.Id).Select(e => new ClientPaymentsDto()
             {
                Id = e.Id,
                Amount = (decimal)e.Amount,
                Date = e.Date,
                InvoiceId = e.InvoiceId,
                ClientName = e.Client.Name,
                PayMethodName = e.PaymentMethod.Name,
                TreasuryName = e.Treasury.Name
             }).AsQueryable();

            var paymentsView = await _service.Pagenation(Paymentdto, 1, 25);

            var model = new PageResultResponse<ClientPaymentsDto>()
            {
                model = paymentsView,
                Page = 1,
                PageSize = 25,
                ModelCount = await Payments.CountAsync()
            };

            return model;
        }
    }
}
