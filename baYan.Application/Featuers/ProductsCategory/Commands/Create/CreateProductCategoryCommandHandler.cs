using baYan.Application.Common.Services;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ProductsCategory.Commands.Create
{
    public class CreateProductCategoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCategoryCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<bool> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var model = new ProductCategory
            {
                Name = request.Dto.Name,
                NormlizedName = request.Dto.Name.NormalizeText(),
            };

            try
            {
                await _unitOfWork.ProductCategories.AddAsync(model);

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
