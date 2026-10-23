using baYan.Application.Featuers.SalesRefund.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.Commands.AddRefund
{
    public record AddRefundCommand(AddSalesRefundDto Refund): IRequest<int>;
}
