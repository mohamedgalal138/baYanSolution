using baYan.Application.Featuers.SupplierPayment.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Queries.GetById
{
    public record GetSupplierPaymentQuery(int Id) : IRequest<AddSupplierPaymentDTO>;
}
