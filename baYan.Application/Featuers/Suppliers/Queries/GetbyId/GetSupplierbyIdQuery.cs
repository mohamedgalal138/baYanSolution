using baYan.Application.Featuers.Suppliers.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetbyId
{
    public record GetSupplierbyIdQuery(int Id) : IRequest<AddSupplierDto>;
}
