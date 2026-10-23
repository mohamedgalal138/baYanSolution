using MediatR;

namespace baYan.Application.Featuers.Products.Queries.GetProductsbyCategoryId
{
    public record class GetProductsByCategoryIdQuery(int CategoryId) : IRequest<List<object>>;
}
