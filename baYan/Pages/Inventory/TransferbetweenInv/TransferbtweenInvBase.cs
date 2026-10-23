using baYan.Components.Layout.Tabs;
using baYan.IServices.Branchs;
using baYan.IServices.Inventories;
using baYan.IServices.Products;
using baYan.IServices.TransferbWarehouse;
using baYan.Pages.Invoice.AddInvoices;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Inventory.TransferbetweenInv
{
    public class TransferbtweenInvBase : ComponentBase
    {

        [Inject] public TabService TabService { get; set; } = default!;
        [Inject] public IProductsServices ProductsServices { get; set; } = default!;
        [Inject] public IBranchServices BranchesServices { get; set; } = default!;
        [Inject] public IInventoriesServices InventoriesServices { get; set; } = default!;
        [Inject] protected IProductsServices _ProductsServices { get; set; } = default!;
        [Inject] protected ITransferbetweenWarehouseServices _WarehouseServices { get; set; } = default!;  


        protected Dictionary<TransferbtweenInvDtoRow, MudAutocomplete<ProductsDto>> AutocompleteRefs = new();

        protected Dictionary<TransferbtweenInvDtoRow, ElementReference> QuantityRefs = new();


        protected TransferbtweenInvDto _Dto { get; set; } = new();

        protected List<LookUpDTO> Inventories { get; set; } = new(); 
        protected List<LookUpDTO> Branchs { get; set; } = new(); 
        protected LookUpDTO? _FromInventorySelecte { get; set; }
        protected LookUpDTO? _ToInventorySelecte { get; set; }
        protected LookUpDTO? _BranchSelecte { get; set; }
        protected bool Isloading { get; set; }
        

        protected async Task LoadInventories()
        {
            Inventories = await InventoriesServices.GetAllLookups();
        }

        protected async Task LoadBranchs()
        {
            Branchs = await BranchesServices.BranchsLookUp();
        }

        protected override async Task OnInitializedAsync()
        {
            Isloading = true;

            await LoadInventories();
            await LoadBranchs();

            if (_Dto.Products == null || !_Dto.Products.Any())
            {
                await AddProduct();
            }


            Isloading = false;
        }

        protected void OnFromInvSelected(LookUpDTO? selected)
        {

            if (selected != null)
            {
                _FromInventorySelecte = selected;
                _Dto.FromInventory = _FromInventorySelecte;
            }
            else
            {
                _FromInventorySelecte = null;
            }
        }

        protected void OnToInvSelected(LookUpDTO? selected)
        {

            if (selected != null)
            {
                _ToInventorySelecte = selected;
                _Dto.ToInventory = _ToInventorySelecte;
            }
            else
            {
                _ToInventorySelecte = null;
            }
        }

        protected async Task<IEnumerable<LookUpDTO>>SearchInventory(string value , CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Inventories.Take(5).ToList();


            return Inventories.Where(e => e.Name.Contains(value)).ToList();

        }

        protected async Task<IEnumerable<LookUpDTO>> SearchBranch(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Branchs.Take(5).ToList();


            return Branchs.Where(e => e.Name.Contains(value)).ToList();

        }

        protected void OnBranchSelected(LookUpDTO? selected)
        {
            if(selected != null)
            {
                _BranchSelecte = selected;
                _Dto.Branch = _BranchSelecte;
            }
            else
            {
                _BranchSelecte = null;
            }
        }

        protected async Task AddProduct()
        {
            if (_Dto.Products.Any(e => e.ProductId == 0))
            {
                var EmptyRaw = _Dto.Products.Where(e => e.ProductId == 0).FirstOrDefault();
                if (AutocompleteRefs.TryGetValue(EmptyRaw, out var M) && M != null)
                    await M.FocusAsync();

            }
            else
            {
                var newRow = new TransferbtweenInvDtoRow
                {
                    Quantity = 1
                };
                _Dto.Products.Add(newRow);

                StateHasChanged();
                await Task.Delay(50);
                if (AutocompleteRefs.TryGetValue(newRow, out var mud) && mud != null)
                    await mud.FocusAsync();
            }


            await Task.CompletedTask;

        }

        protected void RemoveProduct(TransferbtweenInvDtoRow item)
        {
            _Dto.Products.Remove(item);
        }

        protected async Task<IEnumerable<ProductsDto>> SearchProducts(string value, CancellationToken token)
        {

            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<ProductsDto>();

            return await _ProductsServices.GetProductsList(value, token);

        }

        protected async Task OnProductSelected(ProductsDto? product, TransferbtweenInvDtoRow raw)
        {
            raw.SelectedProduct = product;

            if (product != null)
            {
                var existingItem = _Dto.Products.FirstOrDefault(e => e.ProductId == product.Id);
                if (existingItem != null && !Comparer<TransferbtweenInvDtoRow>.Equals(existingItem, raw))
                {
                    existingItem.Quantity += 1;
                    if (QuantityRefs.TryGetValue(existingItem, out var existingQref))
                        await existingQref.FocusAsync();


                    if (AutocompleteRefs.TryGetValue(raw, out var x))
                        await x.ResetAsync();



                }
                else
                {
                    raw.ProductId = product.Id;
                    raw.SelectedProduct.Name = product.Name;

                    if (QuantityRefs.TryGetValue(raw, out var Qref))
                        await Qref.FocusAsync();

                }

            }
            else
            {
                raw.SelectedProduct = null;
                raw.ProductId = 0;
                raw.Quantity = 1;

            }

        }

        protected async Task QuantityHandleKeyPress(KeyboardEventArgs e , TransferbtweenInvDtoRow raw )
        {
            if (e.Key == "Enter") await  AddProduct();
        }

        protected async Task SaveForm()
        {
            var modelId =  await _WarehouseServices.Create(_Dto);
            if (modelId == 0) Application.Current.MainPage.DisplayAlert("خطا", "جدث خطا اثناءالحفظ ..", "موافق");

            TabService.CloseTab(TabService.ActiveTab.Id);
        }

    }
}
