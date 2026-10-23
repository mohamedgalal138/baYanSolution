using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Products.Queries.GetProductsbyCategoryId
{
    public class GetProductsByCategoryIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductsByCategoryIdQuery, List<object>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<List<object>> Handle(GetProductsByCategoryIdQuery request, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Products.GetAll()
                .Where(p=> p.CategoryId == request.CategoryId)
                .Select(p => new 
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.CategoryId
                })
                .ToListAsync(cancellationToken);

            return products.Cast<object>().ToList();
        }
    }
}
