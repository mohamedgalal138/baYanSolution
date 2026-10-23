using baYan.Application.Featuers.Clients.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetClientToJson
{
    public record GetClientToJsonQuery(string value, CancellationToken cancellationToken) : IRequest<List<GetAllClientsDto>>;
}
