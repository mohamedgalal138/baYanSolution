using baYan.Application.Featuers.ProductsCategory.Dto;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetbyId
{
    public class GetProductCategorybyIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductCategorybyIdQuery , AddProductCategoryDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddProductCategoryDto> Handle(GetProductCategorybyIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.ProductCategories.GetAll()
                .Select(e=> new AddProductCategoryDto
                {
                    Id = e.Id,
                    Name = e.Name,
                })
                .FirstOrDefaultAsync(e => e.Id == request.Id);

            return model!;
        }
    }
}
