using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Products.AddProduct;
using baYan.Pages.Products.AddProducts;
using baYan.Pages.Products.ProductIndex;
using baYan.Pages.Products.ViewProduct;
using baYan.ViewModel;

namespace baYan.IServices.Products
{
    public interface IProductsServices
    {
        Task<List<ProductsDto>> GetProductsList(string value, CancellationToken cancellationToken = default);
        Task<PageResponse<ProductIndexDto>> GetAll(string? Search , int Page);
        Task<string> Create(AddProductDto model);
        Task<AddProductDto?> Edit(AddProductDto model);
        Task<AddProductDto?> GetbyId(int Id);
        Task<ProductsDto?> GetbyCode(string code);
        Task<List<ProductsDto?>> GetbyCategoryId(int CategoryId);
        Task<ViewProductDto> View(int Id);
        Task<List<ProductLogDto>> GetProductLog(int Id);
    }
}
