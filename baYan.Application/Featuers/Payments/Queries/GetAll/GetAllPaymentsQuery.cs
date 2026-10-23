using baYan.Application.Featuers.Payments.DTOs;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Payments.Queries.GetAll
{
    public record GetAllPaymentsQuery(int? ClientId , int? InvoiceId , int? PaymentId , DateTime? Date) 
        : IRequest<PageResultResponse<ClientPaymentsDto>>;
}
