using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepo<Client> Clients { get; }
        IBaseRepo<Product> Products { get; }
        IBaseRepo<Invoice> Invoices { get; }
        IBaseRepo<ProductsLog> ProductLogs { get; }
        IBaseRepo<InvoiceDetails> InvoiceDetails { get; }
        IBaseRepo<ExpenseCategory> ExpenseCategories { get; }
        IBaseRepo<Treasury> Treasuries { get; }
        IBaseRepo<Payment> Payments { get; }
        IBaseRepo<Expense> Expenses { get; }
        IBaseRepo<ClienttTransactions>  ClientTransactions { get; }
        IBaseRepo<PaymentMethod> PaymentMethods { get; }
        IBaseRepo<Account> Accounts { get; }
        IBaseRepo<Supplier> Suppliers { get; }
        IBaseRepo<SupplierPayments> SuppliersPayments { get; }
        IBaseRepo<Purchase> Purchases { get; }
        IBaseRepo<PurchaseDetails> PurchaseDetails { get; }
        IBaseRepo<JournalEntry> JournalEntry { get; }
        IBaseRepo<JournalEntryDetails> JournalEntryDetails { get; }
        IBaseRepo<Refund> Refunds { get; }
        IBaseRepo<RefundDetelis> RefundDetalis { get; }
        IBaseRepo<RefundPurchase> RefundPurchase { get; }
        IBaseRepo<RefundPurchaseDetails> RefundPurchaseDetails { get; }
        IBaseRepo<LedgerAccount> LedgerAccounts { get; }
        IBaseRepo<ClientPhones> ClientPhones { get; }
        IBaseRepo<SupplierPhones> SupplierPhones { get; }
        IBaseRepo<Inventory> Inventories { get; }
        IBaseRepo<InventoryProduct> InventoryProducts { get; }
        IBaseRepo<Branch> Branches { get; }
        IBaseRepo<Pos> Pos { get; }
        IBaseRepo<PosDetails> PosDetails { get; }
        IBaseRepo<PosPayment> PosPayments { get; }
        IBaseRepo<CashClient> CashClients { get; }
        IBaseRepo<TreasuryTransActions> TreasuryTransActions { get; }
        IBaseRepo<TransferBetweenWarehouses> TransferBetweenWarehouses { get; }
        IBaseRepo<TransferBetweenWarehousesDetails> TransferBetweenWarehousesDetails {  get; }
        IBaseRepo<AppUser> Users {  get; }
        IBaseRepo<ProductCategory> ProductCategories { get; }
        IBaseRepo<ProductSubCategory> ProductSubCategories { get; }


        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        Task<int> SaveAsync();

    }
}
