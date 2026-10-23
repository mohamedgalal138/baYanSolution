using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetCategoryList
{
    public record  GetCategoryListQuery : IRequest<List<LookUpDTO>>;
}
