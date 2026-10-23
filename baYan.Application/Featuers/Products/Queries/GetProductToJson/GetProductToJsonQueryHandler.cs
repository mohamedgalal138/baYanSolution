using baYan.Application.Featuers.Products.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetProductToJson
{
    public class GetProductToJsonQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductToJsonQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetProductToJsonQuery request, CancellationToken cancellationToken)
        {
            var searchValue = request.value.Split(' ' , StringSplitOptions.RemoveEmptyEntries);
            var products = await _unitOfWork.Products.GetAll()
                .Where(p => searchValue.All(sv => p.Name.Contains(sv) || p.Code.Contains(sv)))
                    .Select(p => new ProductsJsonDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Code = p.Code,
                        Price  = p.Price,
                        PurchasePrice = p.PurchasePrice,
                    })
                    .ToListAsync(cancellationToken);

            return products;
        }
    }

}

