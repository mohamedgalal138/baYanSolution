using baYan.Application.Featuers.Invoices.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetAll
{
    public record GetAllInvoicesQuery(int? ClientId , int? InvoiceId , DateTime? Date) : IRequest<PageResultResponse<InvoicesDto>>;
}
