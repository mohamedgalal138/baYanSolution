using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetSupplierbyId
{
    public class GetSupplierbyIdQuery(int id) : IRequest<Supplier?>
    {
        public int Id = id;
    }
}
