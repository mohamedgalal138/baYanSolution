using baYan.Components.Layout.Tabs;
using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Invoice.viewInvoices;
using baYan.Pages.Purchase.ViewPurchase;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.IServices.Branchs;
using baYan.IServices.Inventories;
using baYan.IServices.Products;
using baYan.IServices.Purchases;
using baYan.IServices.Suppliers;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace baYan.Pages.Purchase.AddPurchase
{
    public class AddPurchaseBase : ComponentBase
    {

        protected EditContext EditContext = default!;

        [Inject] ISupplierServices _SupplierServices { get; set; } = default!;
        [Inject] IProductsServices _ProductsServices { get; set; } = default!;
        [Inject] IPurchaseServices _PurchaseServices { get; set; } = default!;
        [Inject] IInventoriesServices  _InventoriesServices { get; set; } = default!;
        [Inject] IBranchServices  _BranchServices   { get; set; } = default!;
        [Inject] TabService _TabService { get; set; } = default!;

        protected Dictionary<InvoiceProductViewModel, MudAutocomplete<ProductsDto>> AutocompleteRefs = new();

        protected Dictionary<InvoiceProductViewModel, ElementReference> QuantityRefs = new();

        protected Dictionary<InvoiceProductViewModel, ElementReference> PriceRefs = new();

        protected Dictionary<InvoiceProductViewModel, ElementReference> DiscountRefs = new();
        protected List<LookUpDTO> Branches { get; set; } = new();
        protected List<LookUpDTO> Inventories { get; set; } = new();


        protected LookUpDTO? _SelectedBranch { get; set; }
        protected LookUpDTO? _SelectedInventory { get; set; }
        protected PurchaseDto Purchase { get; set; } = new PurchaseDto();
        protected SupplierIndexDto? SelectedSupplier { get; set; } = new();
        protected ProductsDto? SelectedProduct { get; set; } = new ProductsDto();

        [Parameter] public int Id {  get; set; }
        protected bool IsLoading {  get; set; }
        protected bool IsSaving { get; set; }

        protected override async Task OnInitializedAsync()
        {

            IsLoading = true;
            await LoadBranchs();
            await LoadInventories();

            EditContext = new EditContext(Purchase);

            if(Id != 0)
            {

                var EditModel = await _PurchaseServices.GetbyId(Id);
                if(EditModel != null)
                {
                    Purchase = EditModel;
                    _SelectedBranch = EditModel.Branch;
                    _SelectedInventory = EditModel.Inventory;

                    if(Purchase.SupplierId > 0 && SelectedSupplier != null)
                    {
                        SelectedSupplier = new SupplierIndexDto
                        {
                            Id = Purchase.SupplierId,
                            Name = Purchase.SupplierName,
                            Balance = 1
                        };
                    }

                    foreach(var  Product in Purchase.Products)
                    {
                        Product.Price = Math.Round(Product.Price, 2);
                        Product.SelectedProduct = new ProductsDto
                        {
                            Id = Product.Id,
                            Code = Product.ProductCode,
                            Name = Product.ProductName,
                            Price = Math.Round(Product.Price , 2)
                        };
                    }

                    EditContext = new EditContext(Purchase);
                }

            }
            if (Purchase.Products == null || !Purchase.Products.Any())
            {
                await AddProduct();
            }
            IsLoading = false;
            
        }
        
        protected async Task AddProduct()
        {
            if(Purchase.Products.Any(e=> e.ProductId == 0))
            {
                var EmptyRaw = Purchase.Products.Where(e => e.ProductId == 0).FirstOrDefault();
                if (AutocompleteRefs.TryGetValue(EmptyRaw, out var M) && M != null)
                    await M.FocusAsync();

            }
            else
            {
                var newRow = new InvoiceProductViewModel
                {
                    Quantity = 1
                };
                Purchase.Products.Add(newRow);

                StateHasChanged();
                await Task.Delay(50);
                if (AutocompleteRefs.TryGetValue(newRow, out var mud) && mud != null)
                    await mud.FocusAsync();
            }


            await Task.CompletedTask;

        }

        protected async Task<IEnumerable<SupplierIndexDto>> SearchSuppliers(string value , CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<SupplierIndexDto>();

            return await _SupplierServices.GetToSelect(value, cancellationToken);

        }

        protected void OnSupplierSelected(SupplierIndexDto? supplier)
        {

            SelectedSupplier = supplier;
            if(SelectedSupplier != null)
            {
                Purchase.SupplierId = SelectedSupplier.Id;
            }
            else
            {
                SelectedSupplier = null;
            }
        }

        protected async Task<IEnumerable<ProductsDto>> SearchProducts(string value, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<ProductsDto>();
            return await _ProductsServices.GetProductsList(value, cancellationToken);
        }

        protected async Task OnProductSelected(ProductsDto? product, InvoiceProductViewModel raw)
        {
            raw.SelectedProduct = product;

            if (product != null)
            {
                var existingItem = Purchase.Products.FirstOrDefault(e => e.ProductId == product.Id);
                if (existingItem != null && !Comparer<InvoiceProductViewModel>.Equals(existingItem, raw))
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
                    raw.ProductName = product.Name;
                    raw.Price = product.Price;

                    if (QuantityRefs.TryGetValue(raw, out var Qref))
                        await Qref.FocusAsync();

                }

            }
            else
            {
                raw.ProductId = 0;
                raw.ProductName = string.Empty;
                raw.Price = 0;
                raw.Quantity = 1;

            }
        }

        protected async Task QuantityHandleKeyPress(KeyboardEventArgs e , InvoiceProductViewModel raw)
        {
            if (e.Key == "Enter" && PriceRefs.TryGetValue(raw, out var Pref))
                await Pref.FocusAsync();
        }

        protected async Task PriceHandleKeyPress(KeyboardEventArgs e , InvoiceProductViewModel raw )
        {
            if (e.Key == "Enter" && DiscountRefs.TryGetValue(raw, out var Dref))
                await Dref.FocusAsync();

        }

        protected async Task DiscountHandleKeyPress(KeyboardEventArgs e , InvoiceProductViewModel raw)
        {
            if (e.Key == "Enter") await AddProduct();            
        }

        protected void RemoveProduct(InvoiceProductViewModel product)
        {
            Purchase.Products.Remove(product);
        }

        protected async Task<IEnumerable<LookUpDTO>> SearchInventory(string value , CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Inventories.Take(5).ToList();

            return  Inventories.Where(e=> e.Name.Contains(value)).ToList();

        }

        protected void OnInventorySelected(LookUpDTO? Selected)
        {
            if(Selected != null)
            {
                Purchase.Inventory = Selected;
            }
            else
            {
             _SelectedInventory = null;   
            }
        }

        protected async Task<IEnumerable<LookUpDTO>> SearchBranch(string value , CancellationToken cancellationToken)
        {
            if(string.IsNullOrEmpty(value))
                return Branches.Take(5).ToList();

            return Branches.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnBranchSelected(LookUpDTO? Selected)
        {
            if(Selected != null)
            {
                Purchase.Branch = Selected;
            }
            else
            {
                _SelectedBranch = null;
            }
        }

        protected async Task LoadInventories()
        {
            Inventories = await _InventoriesServices.GetAllLookups();
            
        }

        protected async Task LoadBranchs()
        {
            Branches = await _BranchServices.BranchsLookUp();
        }

        protected async Task SavePurchase()
        {
            Purchase.Products.RemoveAll(p => p.ProductId == 0);

            IsSaving = true;
            if(EditContext.Validate())
            {

                var result = await _PurchaseServices.Create(Purchase);
                if (result.isSucces)
                {
                     IsSaving = false;
                    _TabService.OpenSelf($"فاتوره مشتريات رقم {result.Id}", typeof(ViewPurchases), new Dictionary<string, object> { { "Id", result.Id } });
                }
                else
                {
                    IsSaving = false;
                    Application.Current.MainPage.DisplayAlert("خطأ", "حدث خطا ما اثناء الحفظ .. ", "موافق");

                }

            }
            else
            {
                IsSaving = false;
            }

        }

    }
}
