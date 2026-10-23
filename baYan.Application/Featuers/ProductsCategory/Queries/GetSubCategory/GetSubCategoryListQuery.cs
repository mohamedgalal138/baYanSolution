using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetSubCategory
{
    public record  GetSubCategoryListQuery(int CategoryId) : IRequest<List<LookUpDTO>>;
}
