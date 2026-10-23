using baYan.Application.Featuers.Products.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetProduct
{
    public class GetProductQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductQuery, AddProductDto?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AddProductDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var Product = await _unitOfWork.Products.GetAll()
                        .Where(e => e.Id == request.Id)
                        .Select(p => new AddProductDto
                        {
                            Id = p.Id,
                            Barcode = p.barCode,
                            CategoryId = p.CategoryId,
                            Code = p.Code,
                            IsActive = p.IsActive,
                            Name = p.Name,
                            Price = p.Price,
                            SubcategoryId = p.SubCategoryId,
                            ReorderLevel = p.ReorderLevel

                        }).FirstOrDefaultAsync();


            return Product == null ? null : Product;
        }
    }
}
