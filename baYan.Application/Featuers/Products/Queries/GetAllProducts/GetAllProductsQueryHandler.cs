using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Products.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IPagenationService<ProductDto> pagenation) : IRequestHandler<GetAllProductsQuery, PageResultResponse<ProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<ProductDto> _pagenation = pagenation;

        public async Task<PageResultResponse<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {

            var products = _unitOfWork.Products.GetAll().Select(p => new ProductDto
            {
                Id = p.Id,
                Code = p.Code,
                Barcode = p.barCode,
                Name = p.Name,
                Price = p.Price,
                TotalStock = p.InventoryProducts.Sum(e=> e.Quantity)
            });

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchtokens = request.Search.Split(' ' , StringSplitOptions.RemoveEmptyEntries);

                products = products.Where(p => searchtokens.All(w => 
                    (p.Name.Contains(w)) ||  p.Code.Contains(w)));
            }


            var model = await _pagenation.Pagenation(products, request.Page, 25);

            return new PageResultResponse<ProductDto>
            {
                PageSize = 25,
                Page = request.Page,
                model = model,
                ModelCount = products.Count()
            };

        }
    }
}
