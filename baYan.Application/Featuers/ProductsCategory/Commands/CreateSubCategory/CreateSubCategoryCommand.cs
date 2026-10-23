using baYan.Application.Featuers.ProductsCategory.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Commands.CreateSubCategory
{
    public record CreateSubCategoryCommand(AddSubCategoryDto Dto) : IRequest<bool>;
}
