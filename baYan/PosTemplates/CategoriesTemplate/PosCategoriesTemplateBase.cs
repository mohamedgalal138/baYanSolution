using baYan.IServices.Branchs;
using baYan.IServices.Inventories;
using baYan.IServices.PayMethod;
using baYan.IServices.Pos;
using baYan.IServices.Products;
using baYan.IServices.ProductsCategory;
using baYan.IServices.Treasuries;
using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Pos.AddNew;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;


namespace baYan.Components.PosTemplates.CategoriesTemplate
{
    public class PosCategoriesTemplateBase : ComponentBase
    {

        protected EditContext EditContext = default!;
        [Inject] protected IProductsServices ProductService { get; set; } = default!;
        [Inject] protected IPOSInvoiceService PosService { get; set; } = default!;
        [Inject] protected IPayMethodServices PayMethodServices { get; set; } = default!;
        [Inject] protected IInventoriesServices _InventoriesServices { get; set; } = default!;
        [Inject] protected IBranchServices _BranchServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices _TreasuriesServices { get; set; } = default!;

        [Inject] protected IProductsCategoryServices _productCategoryService { get; set; } = default!;


        protected ElementReference BarcodeInputRef;

        protected Dictionary<int, ElementReference> QuantityInputs = new();

        protected Dictionary<int, ElementReference> DiscountInputs = new();


        private int? _pendingFocusProductId;
        protected POSDto Invoice { get; set; } = new();
        protected List<LookUpDTO> PayMethods { get; set; } = new();
        protected List<LookUpDTO> Branchs { get; set; } = new();
        protected List<LookUpDTO> Inventories { get; set; } = new();
        protected List<LookUpDTO> Treasuries { get; set; } = new();

        protected List<LookUpDTO> Categories { get; set; } = new();
        protected LookUpDTO? _SelectedBranch { get; set; }
        protected LookUpDTO? _SelectedInventory { get; set; }
        protected LookUpDTO? _SelectedTreasury { get; set; }
        protected string SearchBarcode { get; set; } = string.Empty;
        protected bool IsPaymentModalOpen { get; set; } = false;
        protected bool IsSaving { get; set; }
        protected bool Isloading { get; set; }
        protected double ChangeDue => (Invoice.Payments.Sum(e => e.Amount) - Invoice.Total);
        public bool ShowErrorPopup { get; set; } = false;
        public string LastNotFoundBarcode { get; set; } = string.Empty;

        private string BarcodeBuffer = "";

        protected ElementReference _ModalRef { get; set; }
        protected Dictionary<int, ElementReference> _InputModalRef = new();

        private bool _focusBarcode;
        private bool _focusModal;


        protected override async Task OnInitializedAsync()
        {
            try
            {
                Isloading = true;
                await GetPayMethods();
                await LoadBranchs();
                await LoadInventories();
                await LoadTreasuries();
                Categories = await _productCategoryService.GetCategoryList();
                EditContext = new EditContext(Invoice);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"الخطا هو :::::::: {ex}");
            }
            finally
            {
                Isloading = false;

            }

        }

        protected async Task GetPayMethods()
        {
            PayMethods = await PayMethodServices.GetLookUps();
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

        protected async Task AddPayMethod(LookUpDTO paymethod)
        {
            if (!Invoice.Payments.Any(e => e.PayMethod.Id == paymethod.Id))
            {
                Invoice.Payments.Add(new PosPaymentsDto
                {
                    PayMethod = new LookUpDTO
                    {
                        Id = paymethod.Id,
                        Name = paymethod.Name
                    }

                });

                StateHasChanged();
                await Task.Yield();
            }
            if (_InputModalRef.TryGetValue(paymethod.Id, out var inputModalRef))
                await inputModalRef.FocusAsync();

        }

        protected void RemovePay(LookUpDTO pay)
        {
            Invoice.Payments.RemoveAll(e => e.PayMethod.Id == pay.Id);

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _focusBarcode = true;
                try { await FocusBarcodeReader(); } catch { }
            }
            if (_focusModal && IsPaymentModalOpen)
            {
                _focusModal = false;
                try { await _ModalRef.FocusAsync(); } catch { }
            }
            else if (_focusBarcode)
            {
                _focusBarcode = false;
                try { await FocusBarcodeReader(); ; } catch { }
            }


            if (_pendingFocusProductId.HasValue)
            {
                var productId = _pendingFocusProductId.Value;
                _pendingFocusProductId = null;
            }
        }

        protected async Task HandlerGlobalBarcode(KeyboardEventArgs e)
        {
            if (IsPaymentModalOpen)
            {
                return;
            }

            if (e.Key.Length == 1 && char.IsDigit(e.Key[0]) && !IsPaymentModalOpen)
            {
                await FocusBarcodeReader();

                BarcodeBuffer += e.Key;

                SearchBarcode = BarcodeBuffer;

            }

            else if (e.Key == "F2")
            {
                OpenPaymentModal();
            }

            else if (e.Key == "Enter")
            {
                if (!string.IsNullOrWhiteSpace(BarcodeBuffer))
                {
                    BarcodeBuffer = "";
                    SearchBarcode = "";
                }
            }

            else if (e.Key == "Backspace" && BarcodeBuffer.Length > 0)
            {
                BarcodeBuffer = BarcodeBuffer[..^1];
                SearchBarcode = BarcodeBuffer;
            }

            await Task.CompletedTask;
        }

        protected async Task HandelPaymentModalKey(KeyboardEventArgs e)
        {
            if (e.Key == "Escape")
            {
                ClosePaymentModal();
                return;
            }


            await Task.CompletedTask;
        }

        protected async Task HandleBarcodeKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter" && !string.IsNullOrWhiteSpace(SearchBarcode))
            {
                await AddProductByBarcodeAsync(SearchBarcode.Trim());

                await FocusBarcodeReader();
            }

        }

        private async Task AddProductByBarcodeAsync(string code)
        {

            var p = await ProductService.GetbyCode(code);
            if (p == null)
            {
                LastNotFoundBarcode = code;
                ShowErrorPopup = true;
                await FocusBarcodeReader();
                return;

            }
            var existingItem = Invoice.Items.FirstOrDefault(i => i.ProductId == p.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                Invoice.Items.Add(new PosCartItemDto
                {
                    ProductId = p.Id,
                    Code = p.Code,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = 1
                });

            }

            CalculateTotals();

            _pendingFocusProductId = p.Id;
            SearchBarcode = string.Empty;

        }

        protected async Task HandleQuantityKeyDown(KeyboardEventArgs e, int productId)
        {
            if (e.Key == "Enter")
            {
                if (DiscountInputs.TryGetValue(productId, out var discountRef))
                {
                    try
                    {
                        await discountRef.FocusAsync();
                    }
                    catch { }
                }
                else
                {

                    await FocusBarcodeReader();
                }
            }
        }

        protected async Task HandleDiscountKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await FocusBarcodeReader();
            }

        }

        protected async Task ClosePopup()
        {
            ShowErrorPopup = false;
            await FocusBarcodeReader();
        }

        protected void RemoveItem(PosCartItemDto item)
        {
            Invoice.Items.Remove(item);
            QuantityInputs.Remove(item.ProductId);
            CalculateTotals();
        }

        protected void CalculateTotals()
        {
            Invoice.Total = (double)Invoice.Items.Sum(i => i.Total + i.Discount);
        }

        protected async Task SaveAndPrint()
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (ChangeDue < 0)
            {
                await mainPage.DisplayAlert("خطأ", "يجب دفع الفاتورة كاملة قبل الحفظ", "موافق");
                return;
            }

            IsSaving = true;
            try
            {
                if (EditContext.Validate())
                {
                    var result = await PosService.Create(Invoice);
                    if (result != 0)
                    {
                        await ResetInvoice();

                    }
                    else
                    {
                        IsSaving = false;
                        await mainPage.DisplayAlert("خطأ", "حدث خطأ أثناء حفظ الفاتورة", "موافق");

                    }
                }

            }
            finally
            {
                IsSaving = false;
            }

        }

        protected async Task ResetInvoice()
        {
            Invoice = new();
            EditContext = new EditContext(Invoice);

            QuantityInputs.Clear();
            DiscountInputs.Clear();

            SearchBarcode = string.Empty;
            await InvokeAsync(StateHasChanged);
            await FocusBarcodeReader();

        }

        private async Task FocusBarcodeReader()
        {
            try
            {
                await BarcodeInputRef.FocusAsync();
            }
            catch { }
        }

        protected void OpenPaymentModal()
        {
            if (Invoice.Items.Count == 0) return;
            IsPaymentModalOpen = true;
            _focusModal = true;
            _focusBarcode = false;
            StateHasChanged();
        }

        protected void ConfirmPayment()
        {
            IsPaymentModalOpen = false;
        }

        protected void ClosePaymentModal()
        {
            IsPaymentModalOpen = false;
            _focusBarcode = true;
            _focusModal = false;
            Invoice.Payments = new();
            StateHasChanged();

        }

        protected async Task<IEnumerable<LookUpDTO>> SearchInventory(string value, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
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
            await Task.CompletedTask;
            if (string.IsNullOrEmpty(value))
                return Branchs.Take(5).ToList();

            return Branchs.Where(e => e.Name.Contains(value)).ToList();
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

        protected async Task<IEnumerable<LookUpDTO>> SearchTreasury(string value, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
            if (string.IsNullOrEmpty(value))
                return Treasuries.Take(5).ToList();

            return Treasuries.Where(e => e.Name.Contains(value)).ToList();
        }

        protected void OnTreasurySelected(LookUpDTO? Selected)
        {
            if (Selected != null)
            {
                _SelectedTreasury = Selected;

                Invoice.Treasury = _SelectedTreasury;
            }
            else
            {
                _SelectedTreasury = null;
            }
        }
    
        public int? SelectedCategoryId { get; set; }

        public List<ProductsDto> VisibleProducts { get; set; } = new();


        public async Task SelectCategory(int? categoryId)
        {
            SelectedCategoryId = categoryId;
            await LoadVisibleProducts();
        }

        public async Task FilterProducts()
        {
            await LoadVisibleProducts();
        }

        private async Task LoadVisibleProducts()
        {
            // بدّل اسم الـ service والدوال بما يقابل عندك
            var source =  await ProductService.GetbyCategoryId(SelectedCategoryId.Value);

            // فلترة live بالاسم أو الكود
            if (!string.IsNullOrWhiteSpace(SearchBarcode))
            {
                var q = SearchBarcode.Trim();
                source = source.Where(x =>
                    (x.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (x.Code?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }

            VisibleProducts = source;
        }

        public void AddProductToCart(ProductsDto p)
        {
            var line = Invoice.Items.FirstOrDefault(x => x.ProductId == p.Id);

            if (line is null)
            {
                Invoice.Items.Add(new PosCartItemDto
                {
                    ProductId = p.Id,
                    Code = p.Code,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = 1
                });
            }
            else
            {
                line.Quantity++;
            }

            CalculateTotals();
        }

        public void ChangeQty(PosCartItemDto item, int delta)  
        {
            item.Quantity += delta;

            if (item.Quantity <= 0)
                Invoice.Items.Remove(item);

            CalculateTotals();
        }


    }
}
