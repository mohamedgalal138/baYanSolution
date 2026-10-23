using baYan.IServices.Inventories;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Inventory.InventoryIndex
{
    public class InventoriesIndexBase : ComponentBase
    {
        [Inject] protected IInventoriesServices _InventoriesServices { get; set; } = default!;
        protected List<InventoriesIndexDto> _Model { get; set; } = new List<InventoriesIndexDto>();
        protected InventoriesIndexDto? _AddModel { get; set; } = new();

        protected bool _IsLoading { get; set; } = true;
        protected bool _IsFaliure { get; set; } 
        protected string _Messsage { get; set; } = string.Empty;
        protected bool _IsAddFormOpen { get; set; }

        protected async Task LoadData()
        {
            _IsLoading = true;
            _Model = await _InventoriesServices.GetAll();
            _IsLoading = false;
        }

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        protected async Task Edit(int id)
        {
            _AddModel = await _InventoriesServices.GetbyId(id);
            if(_AddModel != null)
            {
                OpenForm();
            }
        }

        protected void OpenForm()
        {
            _IsAddFormOpen = true;
        }

        protected void ClearForm()
        {
            _AddModel = new InventoriesIndexDto();
            _IsFaliure = false;
        } 

        protected void CloseForm()
        {
            _IsAddFormOpen = false;
            ClearForm();
        }

        protected async Task SaveForm()
        {
            var Result = await _InventoriesServices.Create(_AddModel);
            if(!Result.isSuccess)
            {
                _IsFaliure = true;
                _Messsage = "هذا المخزن موجود بالفعل";
            }
            else
            {
                ClearForm();
                CloseForm();
                await LoadData();
            }

        }

    }
}
