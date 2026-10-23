using baYan.Components.Layout.Tabs;
using baYan.Pages.Invoice.viewInvoices;
using baYan.IServices.Branchs;
using baYan.IServices.Clients;
using baYan.IServices.Inventories;
using baYan.IServices.Invoices;
using baYan.IServices.Products;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace baYan.Pages.Invoice.AddInvoices;

public partial class InvoiceCreate : ComponentBase
{

    protected EditContext EditContext = default!;

    [Inject] protected IInvoiceServices _InvoiceServices { get; set; } = default!;
    [Inject] protected IClientServices _ClientServices { get; set; } = default!;
    [Inject] protected IProductsServices _ProductsServices { get; set; } = default!;
    [Inject] IInventoriesServices _InventoriesServices { get; set; } = default!;
    [Inject] IBranchServices _BranchServices { get; set; } = default!;
    [Inject] protected TabService _TabService { get; set; } = default!;


    protected Dictionary<InvoiceProductViewModel, MudAutocomplete<ProductsDto>> AutocompleteRefs = new();

    protected Dictionary<InvoiceProductViewModel, ElementReference> QuantityRefs = new();

    protected Dictionary<InvoiceProductViewModel, ElementReference> PriceRefs = new();

    protected Dictionary<InvoiceProductViewModel, ElementReference> DiscountRefs = new();

    protected List<LookUpDTO> Branches { get; set; } = new();
    protected List<LookUpDTO> Inventories { get; set; } = new();

    protected AddInvoiceDto Invoice = new();

    protected ClientAutoComplateDto? _SelectedClient { get; set; }
    protected LookUpDTO? _SelectedBranch { get; set; }
    protected LookUpDTO? _SelectedInventory { get; set; }


    [Parameter] public int Id { get; set; }
    protected bool IsLoading { get; set; }

    [Parameter] public int ClientId {  get; set; }
    [Parameter] public string ClientName { get; set; } = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        IsLoading = true;
        await LoadBranchs();
        await LoadInventories();

        EditContext = new EditContext(Invoice);

        if (Id != 0)
        {

            var EditModel = await _InvoiceServices.GetInvoiceById(Id);
            if (EditModel != null)
            {
                Invoice = EditModel;
                _SelectedBranch = EditModel.Branch;
                _SelectedInventory = EditModel.Inventory;

                if (Invoice.ClientId > 0)
                {
                    _SelectedClient = new ClientAutoComplateDto
                    {
                        Id = Invoice.ClientId,
                        Name = Invoice.ClientName,
                        Balance = 1
                    };
                }

                foreach (var Product in Invoice.Products)
                {
                    Product.Price = Math.Round(Product.Price, 2);

                    Product.SelectedProduct = new ProductsDto
                    {
                        Id = Product.Id,
                        Code = Product.ProductCode,
                        Name = Product.ProductName,
                        Price = Math.Round(Product.Price, 2)
                    };
                }

                EditContext = new EditContext(Invoice);
            }

        }
        if(ClientId != 0)
        {
            Invoice.ClientId = ClientId;
            _SelectedClient = new ClientAutoComplateDto
            {
                Id = ClientId,
                Name = ClientName
            };
        }
        if (Invoice.Products == null || !Invoice.Products.Any())
        {
            await AddProduct();
        }
        IsLoading = false;
    }
    

    protected decimal InvoiceTotal =>
        Invoice.Products.Sum(x => x.Price * x.Quantity);

    protected decimal FinalTotal =>
        (InvoiceTotal - Invoice.Discount ?? 0) +( Invoice.Transfer ?? 0);

    protected async Task AddProduct()
    {
        if (Invoice.Products.Any(e => e.ProductId == 0))
        {
            var EmptyRaw = Invoice.Products.Where(e => e.ProductId == 0).FirstOrDefault();
            if (AutocompleteRefs.TryGetValue(EmptyRaw, out var M) && M != null)
                await M.FocusAsync();

        }
        else
        {
            var newRow = new InvoiceProductViewModel
            {
                Quantity = 1
            };
            Invoice.Products.Add(newRow);

            StateHasChanged();
            await Task.Delay(50);
            if (AutocompleteRefs.TryGetValue(newRow, out var mud) && mud != null)
                await mud.FocusAsync();
        }


        await Task.CompletedTask;
       
    }

    protected void RemoveProduct(InvoiceProductViewModel item)
    {
        Invoice.Products.Remove(item);
    }

    protected async Task<IEnumerable<ClientAutoComplateDto?>> SearchClients(string value , CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(value))
            return Enumerable.Empty<ClientAutoComplateDto>();


        return await _ClientServices.GetClientList(value);


    }

    protected void OnClientSelected(ClientAutoComplateDto? client)
    {
        _SelectedClient = client;
        if(_SelectedClient != null)
        {
            Invoice.ClientId = _SelectedClient.Id;
        }
        else
        {
            _SelectedClient = null;
        }

    }

    protected async Task<IEnumerable<ProductsDto>> SearchProducts(string value , CancellationToken token)
    {

        if (string.IsNullOrEmpty(value))
            return Enumerable.Empty<ProductsDto>();
        return await _ProductsServices.GetProductsList(value, token);

    }

    protected async Task OnProductSelected(ProductsDto? product , InvoiceProductViewModel raw)
    {
        raw.SelectedProduct = product;

        if (product != null)
        {
            var existingItem = Invoice.Products.FirstOrDefault(e => e.ProductId == product.Id);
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

    protected async Task LoadInventories()
    {
        Inventories = await _InventoriesServices.GetAllLookups();

    }

    protected async Task LoadBranchs()
    {
        Branches = await _BranchServices.BranchsLookUp();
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
            Invoice.Inventory = Selected;
        }
        else
        {
            _SelectedInventory = null;
        }
    }

    protected async Task<IEnumerable<LookUpDTO>> SearchBranch(string value, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(value))
            return Branches.Take(5).ToList();

        return Branches.Where(e => e.Name.Contains(value)).ToList();
    }

    protected void OnBranchSelected(LookUpDTO? Selected)
    {
        if (Selected != null)
        {
            Invoice.Branch = Selected;
        }
        else
        {
            _SelectedBranch = null;
        }
    }

    protected async Task QuantityHandleKeyPress(KeyboardEventArgs e, InvoiceProductViewModel raw)
    {
        if (e.Key == "Enter" && PriceRefs.TryGetValue(raw, out var Pref))
            await Pref.FocusAsync();
    }

    protected async Task PriceHandleKeyPress(KeyboardEventArgs e, InvoiceProductViewModel raw)
    {
        if (e.Key == "Enter" && DiscountRefs.TryGetValue(raw, out var Dref))
            await Dref.FocusAsync();

    }

    protected async Task DiscountHandleKeyPress(KeyboardEventArgs e, InvoiceProductViewModel raw)
    {
        if (e.Key == "Enter") await AddProduct();
    }

    protected async Task Save()
    {
        Invoice.Products.RemoveAll(e => e.ProductId == 0);

        IsLoading = true;

        if(EditContext.Validate())
        {
            var Id = await _InvoiceServices.Create(Invoice);
            if(Id != 0)
            {
                 IsLoading = false;
                _TabService.OpenSelf($"فاتوره مبيعات رقم {Id}", typeof(ViewInvoice), new Dictionary<string, object> { { "Id", Id } });
            }
            else
            {
                IsLoading = false;
                Application.Current.MainPage?.DisplayAlert("حطا", "حدث خطا ما اثناء الحفظ", "موافق");
            }
        }
        else
        {
            IsLoading=false;
        }

    }

    protected void CancleInvoice()
    {
        _TabService.OpenSelf($"فاتوره مبيعات رقم {Id}", typeof(ViewInvoice), new Dictionary<string, object> { { "id" , Invoice.Id} });
    }

    protected async Task ResetInvoice()
    {
        _SelectedBranch = null;
        _SelectedClient = null;
        _SelectedInventory = null;
        Invoice = new AddInvoiceDto();
        EditContext = new EditContext(Invoice);
        await AddProduct();

    }
}