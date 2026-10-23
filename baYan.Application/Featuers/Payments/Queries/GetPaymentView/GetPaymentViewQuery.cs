using baYan.Application.Featuers.Payments.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.GetPaymentView
{
    public class GetPaymentViewQuery(int id) : IRequest<PaymentDetailsViewModel?>
    {
        public int Id = id;
    }
}
