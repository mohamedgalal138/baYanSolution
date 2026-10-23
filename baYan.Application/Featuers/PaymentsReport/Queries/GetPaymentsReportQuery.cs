using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.PaymentsReport.Queries
{
    public class GetPaymentsReportQuery : IRequest<IEnumerable<PaidReportViewModel>>
    {
        public string? From { get; set; }
        public string? To { get; set; }
        public int? ClientId { get; set; }
        public int? PayMethod { get; set; }
        public int? TreasuryId { get; set; }

        public GetPaymentsReportQuery(string? from , string? to , int? clientid , int? paymethod , int? treasuryid)
        {
            From = from;
            To = to;
            ClientId = clientid;
            PayMethod = paymethod;
            TreasuryId = treasuryid;
        }

    }
}
