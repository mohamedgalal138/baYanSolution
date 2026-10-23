using baYan.Application.Featuers.ProductsCategory.Dto;
using MediatR;


namespace baYan.Application.Featuers.ProductsCategory.Queries.GetAll
{
    public record  GetAllCategoryQuery : IRequest<List<ProductsCategoryDto>>;

}
