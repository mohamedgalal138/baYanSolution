using baYan.Application.Featuers.CashClients.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.CashClients.Queries.GetClientbySearch
{
    public record GetCashClientbySearchQuery(string SearchQuery, CancellationToken CancellationToken) : IRequest<List<CashClientDto>>;
}
