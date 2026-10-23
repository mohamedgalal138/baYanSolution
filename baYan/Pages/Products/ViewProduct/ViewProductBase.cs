using baYan.Components.Layout.Tabs;
using baYan.IServices.Products;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Products.ViewProduct
{
    public class ViewProductBase : ComponentBase
    {
        [Inject] protected IProductsServices _productsServices { get; set; } = default!;
        [Inject] protected TabService  _TabService { get; set; } = default!;

        protected bool Isloading {  get; set; } 

        protected ViewProductDto _Product { get; set; } = new();
        protected List<ProductLogDto> _ProductLog { get; set; } = new();

        [Parameter] public int Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Isloading = true;

            try
            {
                _Product = await _productsServices.View(Id);
               // await GetLog();
            }
            finally
            {
                Isloading = false;
            }

        }

        protected async Task GetLog()
        {
            _ProductLog = await _productsServices.GetProductLog(Id);
           // StateHasChanged();
        }



    }
}
