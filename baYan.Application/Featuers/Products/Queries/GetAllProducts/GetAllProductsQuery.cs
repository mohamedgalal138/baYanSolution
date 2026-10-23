using baYan.Application.Featuers.Products.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetAllProducts
{
    public record GetAllProductsQuery(string? Search , int Page) : IRequest<PageResultResponse<ProductDto>>;
    
    
}
