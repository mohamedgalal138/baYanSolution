using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Commands.DeletePayment
{
    public class DeletePaymentCommand(int id) : IRequest<string>
    {
        public int Id = id;
    }
}
