using baYan.Application.Common.Interfaces;
using baYan.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Commands.AddProductsFromFile
{
    public class AddProductsRangeCommandHandler : IRequestHandler<AddProductsRangeCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductServices _productServices;

        public AddProductsRangeCommandHandler(IUnitOfWork unitOfWork, IProductServices productServices)
        {
            _productServices = productServices;
            _unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(AddProductsRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var products = await _productServices.UpLoadExcelFile(request.File);

                await _unitOfWork.Products.AddRange(products);

            }
            catch (Exception ex)
            {
                return ex.Message;

            }

            return "Succses";
        }
    }
}
