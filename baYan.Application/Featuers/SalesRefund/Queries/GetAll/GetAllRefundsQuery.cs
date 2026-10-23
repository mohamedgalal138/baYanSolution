using baYan.Application.Featuers.SalesRefund.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.Queries.GetAll
{
    public record GetAllRefundsQuery(int? Id, int? ClientId, DateTime? Date) : IRequest<PageResultResponse<RefundIndexDto>>;
    
}
