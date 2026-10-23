using baYan.Components.Layout.Tabs;
using baYan.IServices.Products;
using Microsoft.AspNetCore.Components;
using baYan.IServices.ProductsCategory;
using baYan.ViewModel;

namespace baYan.Pages.Products.AddProduct
{
    public class AddProductBase : ComponentBase
    {
        [Inject] protected IProductsServices _productsServices { get; set; } = default!;
        [Inject] protected IProductsCategoryServices _categoriesServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;


        protected List<LookUpDTO> Categories { get; set; } = new();
        protected List<LookUpDTO> SubCategories {  get; set; } = new();
        protected AddProductDto? _model { get; set; } = new();

        [Parameter] public int Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await LoadCategories();

            if(Id == 0)
            {
                _model = new AddProductDto();
            }
            else
            {
                _model = await _productsServices.GetbyId(Id);
                await OnCategorySelected();
                if(_model == null)
                {
                    return;
                }
            }

        }

        protected async Task Save()
        {
            if(Id == 0)
            {
                var message = await _productsServices.Create(_model);
                _TabService.CloseTab(_TabService.ActiveTab.Id);
                _TabService.OpenTab("المنتجات", typeof(ProductIndex.ProductIndex), new() { { "", message } });

            }
            else
            {
                var message = await _productsServices.Create(_model);
                _TabService.CloseTab(_TabService.ActiveTab.Id);
                _TabService.OpenTab($"{_model.Name}", typeof(ViewProduct.ProductView), new() { { "Id",_model.Id} });
            }


        }

        protected async Task LoadCategories()
        {
            Categories = await _categoriesServices.GetCategoryList();
        }

        protected async Task OnCategorySelected()
        {
            SubCategories = await _categoriesServices.GetSubCategoryList(_model.CategoryId);
        }


    }
}
