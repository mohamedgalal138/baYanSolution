using baYan.Application.Featuers.ProductsCategory.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetbyId
{
    public record GetProductCategorybyIdQuery(int Id) : IRequest<AddProductCategoryDto>;
}
