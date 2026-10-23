using baYan.Components.Layout.Tabs;
using baYan.IServices.Branchs;
using baYan.IServices.CashClients;
using baYan.IServices.Inventories;
using baYan.IServices.Pos;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Pos.PosIndex
{
    public class PosIndexBase : ComponentBase
    {
        protected PageResponse<PosIndexDto> _Response { get; set; } = new();

        [Inject] protected IPOSInvoiceService _POSService { get; set; } = default!;
        [Inject] protected IInventoriesServices _InventoriesServices { get; set; } = default!;
        [Inject] protected IBranchServices _BranchServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices _TreasuriesServices { get; set; } = default!;
        [Inject] protected ICashClientServices _CashClientServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;


        protected List<LookUpDTO> Branchs { get; set; } = new();
        protected List<LookUpDTO> Inventories { get; set; } = new();
        protected List<LookUpDTO> Treasuries { get; set; } = new();



        protected LookUpDTO? _SelectedBranch { get; set; }
        protected LookUpDTO? _SelectedInventory { get; set; }
        protected LookUpDTO? _SelectedTreasury { get; set; }
        protected CashClientLookUpDTO? _SelectedClient { get; set; }

        protected int? PosId { get; set; }
        protected DateTime? Date { get; set; }
        protected int? ClientId { get; set; }
        protected int? BranchId { get; set; }
        protected int? TreasuryId { get; set; }
        protected int? InventoryId { get; set; }


        protected bool IsLoading { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;
                await GetAllData();
                await LoadBranchs();
                await LoadInventories();
                await LoadTreasuries();
            }
            catch(Exception ex)
            {
              await Application.Current.Windows[0].Page.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
            
        }

        protected async Task GetAllData()
        {
            DateOnly? dateTime = new DateOnly();
            
            if (Date.HasValue) dateTime = DateOnly.FromDateTime(Date.Value);
            else dateTime = null;

            _Response = await _POSService.GetAll(PosId,dateTime, ClientId, BranchId, TreasuryId, InventoryId);
        }

        protected async Task LoadInventories()
        {
            Inventories = await _InventoriesServices.GetAllLookups();
        }

        protected async Task LoadBranchs()
        {
            Branchs = await _BranchServices.BranchsLookUp();
        }

        protected async Task LoadTreasuries()
        {
            Treasuries = await _TreasuriesServices.GetTreasriesLookUp();
        }

        protected async Task<IEnumerable<LookUpDTO>> SearchInventory(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Inventories.Take(5).ToList();

            return Inventories.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnInventorySelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedInventory = Selected;
                InventoryId = _SelectedInventory.Id;
            }
            else
            {
                _SelectedInventory = null;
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

        protected async Task<IEnumerable<LookUpDTO>> SearchTreasury(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Treasuries.Take(5).ToList();

            return Treasuries.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnTreasurySelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedTreasury = Selected;

                _SelectedTreasury = _SelectedTreasury;
                TreasuryId = _SelectedTreasury.Id;
            }
            else
            {
                _SelectedTreasury = null;
            }
        }

        protected async Task<IEnumerable<CashClientLookUpDTO>> SearchClients(string value, CancellationToken cancellationToken)
        {
           
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<CashClientLookUpDTO>();

            return await _CashClientServices.GetCashClientbySearch(value, cancellationToken);
        }

        protected void OnClientSelected(CashClientLookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedClient = Selected;
                ClientId = _SelectedClient.Id;
            }
            else
            {
                _SelectedClient = null;
            }
        }

        protected async Task Reset()
        {
            PosId = null;
            Date = null;
            ClientId = null;
            BranchId = null;
            TreasuryId = null;
            InventoryId = null;

            _SelectedBranch = null;
            _SelectedInventory = null;
            _SelectedTreasury = null;

            await GetAllData();

        }
    }
}
