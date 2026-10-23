using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.InvoicesReport.Queries
{
    public class GetInvoicesReportQuery(string? from , string? to , int? clientid , int? state) : IRequest<IEnumerable<InvoicesReportViewModel>>
    {
        public string? From = from;
        public string? To = to;
        public int? Clientid = clientid;
        public int? State = state;
    }
}
