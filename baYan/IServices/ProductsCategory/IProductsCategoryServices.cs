using baYan.Pages.ProductsCategory;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.ProductsCategory
{
    public interface IProductsCategoryServices
    {
        Task<List<ProductCategoryDto>> GetAll();

        Task<bool> Create(AddProductCategoryDto dto);

        Task<AddProductCategoryDto?> GetbyId(int id);

        Task<List<LookUpDTO>> GetCategoryList();

        Task<List<LookUpDTO>> GetSubCategoryList(int CategoryId);

        Task<bool> CreateSubCategory(AddSubCategoryDto dto);
    }
}
