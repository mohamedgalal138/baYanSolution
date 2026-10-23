using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetProductByCode
{
    public class GetProductByCodeQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductByCodeQuery, object?>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<object?> Handle(GetProductByCodeQuery request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.Products.GetAll()
                .Where(p=> p.Code == request.Code)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Code,
                    p.Price,
                })
                .FirstOrDefaultAsync(cancellationToken);
            return product;
        }
    }
}
