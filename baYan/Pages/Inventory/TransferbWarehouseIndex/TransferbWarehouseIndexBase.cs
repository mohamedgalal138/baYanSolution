using baYan.Components.Layout.Tabs;
using baYan.IServices.Branchs;
using baYan.IServices.Inventories;
using baYan.IServices.TransferbWarehouse;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Inventory.TransferbWarehouseIndex
{
    public class TransferbWarehouseIndexBase : ComponentBase
    {
        [Inject] protected ITransferbetweenWarehouseServices WarehouseServices { get; set; } = default!;
        [Inject] protected IInventoriesServices _InventoriesServices { get; set; } = default!;

        [Inject] protected IBranchServices _BranchServices { get; set; } = default!;

        [Inject] protected TabService TabService { get; set; } = default!;

        protected PageResponse<TransferbWarehouseIndexDto> _Response { get; set; } = new();

        protected List<LookUpDTO> Branchs { get; set; } = new();
        protected List<LookUpDTO> Inventories { get; set; } = new();


        protected LookUpDTO? _SelectedBranch { get; set; }
        protected LookUpDTO? _SelectedFromInventory { get; set; }
        protected LookUpDTO? _SelectedToInventory { get; set; }


        protected int? Id {  get; set; }
        protected DateTime? Date { get; set; }
        protected int? From { get; set; }
        protected int? To { get; set; }
        protected int? BranchId { get; set; }
        protected bool Isloading { get; set; }


        protected override async Task OnInitializedAsync()
        {
            Isloading = true;
            await LoadDate();
            await LoadBranchs();
            await LoadInventories();
            Isloading = false;
        }

        protected async Task LoadDate()
        {
            Isloading = true;
            _Response = await WarehouseServices.GetAll( Id , Date , From , To , BranchId );
            Isloading = false;
        }

        protected async Task LoadInventories()
        {
            Inventories = await _InventoriesServices.GetAllLookups();
        }

        protected async Task LoadBranchs()
        {
            Branchs = await _BranchServices.BranchsLookUp();
        }


        protected async Task<IEnumerable<LookUpDTO>> SearchInventory(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Inventories.Take(5).ToList();

            return Inventories.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnFromInventorySelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedFromInventory = Selected;
                From = _SelectedFromInventory.Id;
            }
            else
            {
                _SelectedFromInventory = null;
            }
        }

        protected void OnToInventorySelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedToInventory = Selected;
                To = _SelectedToInventory.Id;
            }
            else
            {
                _SelectedToInventory = null;
            }
        }

        protected async Task<IEnumerable<LookUpDTO>> SearchBranch(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Branchs.Take(5).ToList();

            return Branchs.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnBranchSelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedBranch = Selected;
                BranchId = _SelectedBranch.Id;
            }
            else
            {
                _SelectedBranch = null;
            }
        }

        protected async Task Reset()
        {
            _SelectedBranch = null;
            _SelectedFromInventory = null;
            _SelectedToInventory = null;

            Id = null;
            Date = null;
            From = null;
            To = null;
            BranchId = null;

            await LoadDate();
        }

    }
}
