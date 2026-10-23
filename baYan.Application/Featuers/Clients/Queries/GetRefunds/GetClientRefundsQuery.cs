using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Queries.GetRefunds
{
    public class GetClientRefundsQuery(int id) : IRequest<object>
    {
        public int Id = id;
    }
}
