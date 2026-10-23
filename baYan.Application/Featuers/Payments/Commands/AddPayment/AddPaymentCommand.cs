using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Commands.AddPayment
{
    public record AddPaymentCommand(AddPaymentViewModel model) : IRequest<int>;

}
