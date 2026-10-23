using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetProductByCode
{
    public record GetProductByCodeQuery(string Code) : IRequest<object?>
    {
    }
}
