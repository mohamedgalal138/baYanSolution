using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Commands.AddProduct
{
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand , string>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            var ChackProduct = await _unitOfWork.Products.GetBy(request.Product.Id);
            if (ChackProduct != null) return "يوجد منتج بهذا الكود مسبقا";

            var model = new Product();
            model.barCode = DateTime.Now.ToString("yyMMddHHmm");
            model.Name = request.Product.Name;
            model.Price = request.Product.Price;
            model.Code = request.Product.Code;

            await _unitOfWork.Products.AddAsync(model);

            await _unitOfWork.SaveAsync();

            return "Succses";
        }
    }
}
