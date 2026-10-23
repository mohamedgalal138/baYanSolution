using baYan.Application.Common.Services;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;



namespace baYan.Application.Featuers.ProductsCategory.Commands.Edit
{
    public class EditProductCategoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditProductCategoryCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<bool> Handle(EditProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.ProductCategories.GetAll()
                .FirstOrDefaultAsync(e=> e.Id == request.Dto.Id);

            if (model == null) return false;

            try
            {
                model.Name = request.Dto.Name;
                model.NormlizedName = request.Dto.Name.NormalizeText();

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
    }
}
