using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Commands.AddInvoice
{
    public record AddInvoiceCommand(AddInvoiceDto Dto) : IRequest<int>;
}
