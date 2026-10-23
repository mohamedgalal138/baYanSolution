using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetProfile
{
    public class GetSupplierProfileQuery(int id) : IRequest<Profile>
    {
        public int Id = id;
    }
}
