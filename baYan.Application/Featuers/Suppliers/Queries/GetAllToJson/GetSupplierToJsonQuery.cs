using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetAllToJson
{
    public record GetSupplierToJsonQuery(string value , CancellationToken CancellationToken) : IRequest<object>;
}
