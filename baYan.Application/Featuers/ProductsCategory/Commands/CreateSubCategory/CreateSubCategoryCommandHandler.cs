using baYan.Application.Common.Services;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;


namespace baYan.Application.Featuers.ProductsCategory.Commands.CreateSubCategory
{
    public class CreateSubCategoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateSubCategoryCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<bool> Handle(CreateSubCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {

                await _unitOfWork.ProductSubCategories.AddAsync(new ProductSubCategory
                {
                    Name = request.Dto.Name,
                    NormlizedName = request.Dto.Name.NormalizeText(),
                    CategoryId = request.Dto.CategoryId,
                });

                await _unitOfWork.SaveAsync();

            }catch (Exception ex)
            {
                return false;
            }

            return true;
        }
    }
}
