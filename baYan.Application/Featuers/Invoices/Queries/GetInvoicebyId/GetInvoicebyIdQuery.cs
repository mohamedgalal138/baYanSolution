using baYan.Application.Featuers.Invoices.Commands.AddInvoice;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoicebyId
{
    public record GetInvoicebyIdQuery(int Id) : IRequest<AddInvoiceDto?>;
}
