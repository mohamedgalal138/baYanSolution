using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetCategoryList
{
    public class GetCategoryListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCategoryListQuery , List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<LookUpDTO>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.ProductCategories.GetAll()
                            .Select(c => new LookUpDTO
                            {
                                Id = c.Id,
                                Name = c.Name,
                            }).ToListAsync();

            return list;
        }
    }
}
