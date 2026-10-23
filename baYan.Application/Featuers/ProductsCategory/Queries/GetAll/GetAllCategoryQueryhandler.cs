using baYan.Application.Featuers.ProductsCategory.Dto;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetAll
{
    public class GetAllCategoryQueryhandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCategoryQuery, List<ProductsCategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<List<ProductsCategoryDto>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.ProductCategories.GetAll().Select(e => new ProductsCategoryDto
            {
                Id = e.Id,
                Name = e.Name,
                ProductsCount = e.Products.Count(),
                SubCategories = e.SubCategories.Select(c=> new ProductSubCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductsCount = c.Products.Count()

                }).ToList()

            }).ToListAsync();

            return list;
        }
    }
}
