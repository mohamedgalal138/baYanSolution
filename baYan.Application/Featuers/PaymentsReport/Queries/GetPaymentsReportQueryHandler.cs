using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.PaymentsReport.Queries
{
    public class GetPaymentsReportQueryHandler : IRequestHandler<GetPaymentsReportQuery, IEnumerable<PaidReportViewModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetPaymentsReportQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<PaidReportViewModel>> Handle(GetPaymentsReportQuery request, CancellationToken cancellationToken)
        {
            var model =  _unitOfWork.Payments.GetAll();

            if (!string.IsNullOrEmpty(request.From) && !string.IsNullOrEmpty(request.To))
            {
                DateTime.TryParse(request.From, out var From);
                DateTime.TryParse(request.To, out var To);
                model = model.Where(p => p.Date >= From && p.Date <= To);
            }

            if (request.ClientId.HasValue)
                model = model.Where(e=> e.ClientId == request.ClientId);

            if(request.TreasuryId.HasValue)
                model = model.Where(e=> e.TreasuryId == request.TreasuryId);

            if(request.PayMethod.HasValue)
                model = model.Where(e=> e.PaymentMethodId == request.PayMethod);

            var Result = await model.Select(p => new PaidReportViewModel()
            {
                Amount = p.Amount,
                ClientName = p.Client.Name,
                Date = p.Date,  
                Id = p.Id,
                InvoiceId = p.InvoiceId,
                PaymentMethod = p.PaymentMethod.Name,
                Treasury = p.Treasury.Name,

            }).ToListAsync();

            return Result;
        }
    }
}
