

using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.ProductsCategory.Queries.GetSubCategory
{
    public class GetSubCategoryListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSubCategoryListQuery , List<LookUpDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<LookUpDTO>> Handle(GetSubCategoryListQuery request, CancellationToken cancellationToken)
        {
            var SubList = await _unitOfWork.ProductSubCategories.GetAll()
                .Where(e => e.CategoryId == request.CategoryId).Select(e => new LookUpDTO
                {
                    Id = e.Id,
                    Name = e.Name,

                }).ToListAsync();

            return SubList;
        }
    }
}
