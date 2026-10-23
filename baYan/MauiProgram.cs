using baYan.Components.Layout.Tabs;
using baYan.IServices.AccountsTree;
using baYan.IServices.Branchs;
using baYan.IServices.CashClients;
using baYan.IServices.ClientPayments;
using baYan.IServices.Clients;
using baYan.IServices.Expenses;
using baYan.IServices.ExpensesCategory;
using baYan.IServices.Inventories;
using baYan.IServices.Invoices;
using baYan.IServices.JournalEntries;
using baYan.IServices.PayMethod;
using baYan.IServices.Pos;
using baYan.IServices.Products;
using baYan.IServices.ProductsCategory;
using baYan.IServices.Purchases;
using baYan.IServices.SalesRefund;
using baYan.IServices.SupplierPayments;
using baYan.IServices.Suppliers;
using baYan.IServices.TransferbWarehouse;
using baYan.IServices.Treasuries;
using baYan.IServices.Users;
using baYan.Pages.Users.CreateUser.Services;
using baYan.Services;
using baYan.Services.AccountsTree;
using baYan.Services.CashClients;
using baYan.Services.Client;
using baYan.Services.ClientPayments;
using baYan.Services.ExCategory;
using baYan.Services.Expenses;
using baYan.Services.Inventories;
using baYan.Services.Invoices;
using baYan.Services.JournalEntries;
using baYan.Services.PayMethod;
using baYan.Services.Pos;
using baYan.Services.Products;
using baYan.Services.ProductsCategory;
using baYan.Services.Purchases;
using baYan.Services.SalesRefund;
using baYan.Services.SupplierPayments;
using baYan.Services.Suppliers;
using baYan.Services.TransferbWarehouse;
using baYan.Services.Treasuries;
using baYan.Services.Users;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MudBlazor;
using MudBlazor.Services;
using QuestPDF.Infrastructure;

namespace baYan
{
    public static class MauiProgram
    {

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

                builder.UseMauiApp<App>()
                        .ConfigureFonts(fonts =>
                        {
                            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");

                        });

                builder.Services.AddMauiBlazorWebView();
                builder.Services.AddAuthorizationCore();


                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };

                builder.Services.AddScoped(sp => new HttpClient(handler)
                {
                    BaseAddress = new Uri("https://localhost:7261/api/")
                });


            builder.Services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
                config.SnackbarConfiguration.PreventDuplicates = false;
                config.SnackbarConfiguration.NewestOnTop = false;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 10000;
                config.SnackbarConfiguration.HideTransitionDuration = 500;
                config.SnackbarConfiguration.ShowTransitionDuration = 500;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
            });

            builder.Services.AddScoped<AuthenticationServices>();
            builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
                            sp.GetRequiredService<AuthenticationServices>());

            builder.Services.AddScoped<IClientServices, ClientServices>();
                builder.Services.AddScoped<IInvoiceServices, InvoiceServices>();
                builder.Services.AddScoped<IProductsServices, ProductsServices>();
                builder.Services.AddScoped<ISupplierServices, SupplierServices>();
                builder.Services.AddScoped<IExpensesServices, ExpensesServices>();
                builder.Services.AddScoped<ITreasuriesServices, TreasuriesServices>();
                builder.Services.AddScoped<IExCategoryServices, ExCategoryServices>();
                builder.Services.AddScoped<IPayMethodServices, PayMethodServices>();
                builder.Services.AddScoped<IAccountsTreeServices, AccountsTreeServices>();
                builder.Services.AddScoped<IJournalEntryServices, JournalEntryServices>();
                builder.Services.AddScoped<IClientPaymentServices, ClientPaymentServices>();
                builder.Services.AddScoped<IInventoriesServices, InventoriesServices>();
                builder.Services.AddScoped<IPurchaseServices, PurchaseServices>();
                builder.Services.AddScoped<ISupplierPaymentsServices, SupplierPaymentsServices>();
                builder.Services.AddScoped<IBranchServices, BranchServices>();
                builder.Services.AddScoped<IPOSInvoiceService, POSInvoiceService>();
                builder.Services.AddScoped<ICashClientServices, CashClientServices>();
                builder.Services.AddScoped<ITransferbetweenWarehouseServices, TransferbetweenWarehouseServices>();
                builder.Services.AddScoped<ISalesRefundServices, SalesRefundServices>();
                builder.Services.AddScoped<IUserServices, UserServices>();
                builder.Services.AddScoped<IUserPermissionsService, MockUserPermissionsService>();
                builder.Services.AddScoped<IProductsCategoryServices, ProductsCategoryServices>();

                builder.Services.AddSingleton<TabService>();
                builder.Services.AddSingleton<AppSession>();

                QuestPDF.Settings.License = LicenseType.Community;


#if DEBUG

                builder.Services.AddBlazorWebViewDeveloperTools();
                builder.Logging.AddDebug();

#endif


            return builder.Build();


        }
    }
}
