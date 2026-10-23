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

namespace baYan.Application.Featuers.InvoicesReport.Queries
{
    public class GetInvoicesReportQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInvoicesReportQuery, IEnumerable<InvoicesReportViewModel>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<IEnumerable<InvoicesReportViewModel>> Handle(GetInvoicesReportQuery request, CancellationToken cancellationToken)
        {
            var model = _unitOfWork.Invoices.GetAll();

            if (!string.IsNullOrEmpty(request.From) && !string.IsNullOrEmpty(request.To))
            {
               var From = DateTime.Parse(request.From);
               var To   = DateTime.Parse(request.To);
                model = model.OrderBy(e=> e.Date).Where(i => i.Date >= From && i.Date <= To);
            }

            if (request.State.HasValue)
            {
                switch (request.State)
                {
                    //case 1:
                    //    model = model.Where(i => i.TotalOver == i.Payments.Sum(p => p.Amount));
                    //break;

                    //case 2:
                    //    model = model.Where(i => i.TotalOver > i.Payments.Sum(p => p.Amount) && i.Payments.Sum(p => p.Amount) > 0);
                    //break;

                    case 3:

                        model = model.Where(i => i.Payments.Sum(p => p.Amount) == 0);
                    break;

                }
            }

            if (request.Clientid.HasValue)
            {
                model = model.Where(i => i.ClientId == request.Clientid);
            }


            var result = await model.Select(i => new InvoicesReportViewModel
            {
                InvoiceId = i.Id,
                Date = i.Date.ToString("yyyy/MM/dd"),
                ClientId = i.Client.Id,
                ClientName = i.Client.Name,
                //Total = i.TotalOver,
                PaidAmount = i.Payments.Sum(p => p.Amount),
                //Outstanding = i.TotalOver - i.Payments.Sum(p => p.Amount),
                TotalRefund = i.refunds.Sum(r => r.Total)
            }).ToListAsync();


            return result;

        }
    }
}
