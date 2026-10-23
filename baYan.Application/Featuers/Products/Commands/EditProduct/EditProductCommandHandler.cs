using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Commands.EditProduct
{
    public class EditProductCommandHandler : IRequestHandler<EditProductCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EditProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }
        public async Task<int> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {

            var Product = await _unitOfWork.Products.GetByIdAsync(request.model.Id);
            if (Product == null)
            {
                return 0;
            }
            Product.Name = request.model.Name;
            Product.Code = request.model.Code;
            Product.Price = request.model.Price;


            await _unitOfWork.SaveAsync();

            return Product.Id;
        }
    }
}
