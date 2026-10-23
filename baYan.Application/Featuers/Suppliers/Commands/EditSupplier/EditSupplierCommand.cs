using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Commands.EditSupplier
{
    public record EditSupplierCommand(AddSupplierDto model) : IRequest<SupplierIndexDto>;
}
