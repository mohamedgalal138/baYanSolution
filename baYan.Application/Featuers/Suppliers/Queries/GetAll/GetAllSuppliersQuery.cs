using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetAll
{
    public record GetAllSuppliersQuery(string? name , int? invoiceNo , int? Id) : IRequest<PageResultResponse<SupplierIndexDto>>;
}
