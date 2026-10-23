using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.SetUpPayment
{
    public class SetUpPaymentQuery(int clientid , int? invoiceid) : IRequest<AddPaymentViewModel>
    {
        public int ClientId = clientid;
        public int? InvoiceId = invoiceid;
    }
}
