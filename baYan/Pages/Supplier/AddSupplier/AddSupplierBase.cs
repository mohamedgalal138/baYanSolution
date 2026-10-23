using baYan.Components.Layout.Tabs;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.IServices.Suppliers;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Supplier.AddSupplier
{
    public class AddSupplierBase : ComponentBase
    {
        [Inject] protected ISupplierServices _SupplierServices { get; set; } = default!;

        [Inject] protected TabService _TabService { get; set; } = default!;

        protected AddSupplierDto _model { get; set; } 

        [Parameter] public int Id { get; set; }

        protected bool Isloading { get; set; }

        protected bool IsProcessing { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Isloading = true;

                if (Id != 0)
                {
                    _model = await _SupplierServices.GetbyId(Id);
                }
                else
                {
                    _model = new AddSupplierDto();
                    AddPhone();
                }
            }
            finally
            {
                Isloading = false;

            }




        }

        protected void AddPhone()
        {
            _model.SupplierPhonsDtos.Add( new SupplierPhonsDto()); 
        }

        protected void Remove(SupplierPhonsDto phonsDto)
        {
            _model.SupplierPhonsDtos.Remove(phonsDto);
        }

        protected async Task Save ()
        {
            IsProcessing = true;
            StateHasChanged();

            try
            {
                var Message = await _SupplierServices.Create(_model);

                _TabService.CloseTab(_TabService.ActiveTab.Id);
                _TabService.OpenTab("الموردين", typeof(SupplierIndex.SupplierIndex), new Dictionary<string, object> { { "Message", Message } });

            }
            finally
            {
                IsProcessing = false;
                StateHasChanged();


            }



        }


    }
}
