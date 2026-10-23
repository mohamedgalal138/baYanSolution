using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.GetById
{
    public record GetPaymentByIdQuery(int Id) : IRequest<AddPaymentViewModel?>;


}
