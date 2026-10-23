using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoiceRefunds
{
    public class GetInvoiceRefundsQuery(int id) : IRequest<object>
    {
        public int Id = id;
    }
}
