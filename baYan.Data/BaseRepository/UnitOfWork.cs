using baYan.Data.Data;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using Microsoft.EntityFrameworkCore.Storage;


namespace baYan.Data.BaseRepository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IDbContextTransaction _transaction;

        public IBaseRepo<Client> Clients { get; private set; } 
        public IBaseRepo<Product> Products { get; private set; }
        public IBaseRepo<Invoice> Invoices { get; private set; }
        public IBaseRepo<ProductsLog> ProductLogs { get; private set; }
        public IBaseRepo<InvoiceDetails> InvoiceDetails { get; private set; }
        public IBaseRepo<Payment> Payments { get; private set; }
        public IBaseRepo<ExpenseCategory> ExpenseCategories { get; private set; }
        public IBaseRepo<Treasury> Treasuries { get; private set; }
        public IBaseRepo<Expense> Expenses { get; private set; }
        public IBaseRepo<ClienttTransactions> ClientTransactions { get; private set; }
        public IBaseRepo<PaymentMethod> PaymentMethods { get; private set; }
        public IBaseRepo<Account> Accounts { get; private set; }
        public IBaseRepo<Supplier> Suppliers { get; private set; }
        public IBaseRepo<SupplierPayments> SuppliersPayments { get; private set; }
        public IBaseRepo<Purchase> Purchases { get; private set; }
        public IBaseRepo<PurchaseDetails> PurchaseDetails { get; private set; }
        public IBaseRepo<JournalEntry> JournalEntry { get; private set; }
        public IBaseRepo<JournalEntryDetails> JournalEntryDetails { get; private set; }
        public IBaseRepo<Refund> Refunds { get; private set; }
        public IBaseRepo<RefundDetelis> RefundDetalis {  get; private set; }
        public IBaseRepo<RefundPurchase> RefundPurchase {  get; private set; }
        public IBaseRepo<RefundPurchaseDetails> RefundPurchaseDetails { get; private set; }
        public IBaseRepo<LedgerAccount> LedgerAccounts { get; private set; }
        public IBaseRepo<ClientPhones> ClientPhones { get; private set; }
        public IBaseRepo<SupplierPhones> SupplierPhones { get; private set; }
        public IBaseRepo<Inventory> Inventories { get; private set; }
        public IBaseRepo<InventoryProduct> InventoryProducts { get; private set; }
        public IBaseRepo<Branch> Branches { get; private set; }
        public IBaseRepo<Pos> Pos { get; private set; }
        public IBaseRepo<PosDetails> PosDetails { get; private set; }
        public IBaseRepo<PosPayment> PosPayments { get; private set; }
        public IBaseRepo<CashClient> CashClients { get; private set; }
        public IBaseRepo<TreasuryTransActions> TreasuryTransActions { get; private set; }
        public IBaseRepo<TransferBetweenWarehouses> TransferBetweenWarehouses { get; private set; }
        public IBaseRepo<TransferBetweenWarehousesDetails> TransferBetweenWarehousesDetails { get; private set; }
        public IBaseRepo<AppUser> Users { get; private set; }
        public IBaseRepo<ProductCategory> ProductCategories { get; private set; }
        public IBaseRepo<ProductSubCategory> ProductSubCategories { get; private set; }


        public UnitOfWork( AppDbContext context )
        {
            _context = context;


            Clients = new BaseRepo<Client>(_context);
            Products = new BaseRepo<Product>(_context);
            Invoices = new BaseRepo<Invoice>(_context);
            ProductLogs = new BaseRepo<ProductsLog>(_context);
            InvoiceDetails = new BaseRepo<InvoiceDetails>(_context);
            Treasuries = new BaseRepo<Treasury>(_context);
            Expenses = new BaseRepo<Expense>(_context);
            Payments = new BaseRepo<Payment>(_context);
            ExpenseCategories = new BaseRepo<ExpenseCategory>(_context);
            ClientTransactions = new BaseRepo<ClienttTransactions>(_context);
            PaymentMethods= new BaseRepo<PaymentMethod>(_context);
            Accounts = new BaseRepo<Account>(_context);
            SuppliersPayments = new BaseRepo<SupplierPayments>(_context);
            Suppliers = new BaseRepo<Supplier>(_context);
            Purchases = new BaseRepo<Purchase>(_context);
            PurchaseDetails = new BaseRepo<PurchaseDetails>(_context);
            JournalEntry = new BaseRepo<JournalEntry>(_context);
            JournalEntryDetails = new BaseRepo<JournalEntryDetails>(_context);
            Refunds = new BaseRepo<Refund>(_context);
            RefundDetalis = new BaseRepo<RefundDetelis>(_context);
            RefundPurchase = new BaseRepo<RefundPurchase>(_context);
            RefundPurchaseDetails = new BaseRepo<RefundPurchaseDetails>(_context);
            LedgerAccounts = new BaseRepo<LedgerAccount>(_context);
            ClientPhones = new BaseRepo<ClientPhones>(_context);
            SupplierPhones = new BaseRepo<SupplierPhones>(_context);
            Inventories = new BaseRepo<Inventory>(_context);
            InventoryProducts = new BaseRepo<InventoryProduct>(_context);
            Branches = new BaseRepo<Branch>(_context);
            Pos = new BaseRepo<Pos>(_context);
            CashClients = new BaseRepo<CashClient>(_context);
            PosPayments = new BaseRepo<PosPayment>(_context);
            PosDetails = new BaseRepo<PosDetails>(_context);
            TreasuryTransActions = new BaseRepo<TreasuryTransActions>(_context);
            TransferBetweenWarehouses = new BaseRepo<TransferBetweenWarehouses>(_context);
            TransferBetweenWarehousesDetails = new BaseRepo<TransferBetweenWarehousesDetails>(_context);
            Users = new BaseRepo<AppUser>(_context);
            ProductCategories = new BaseRepo<ProductCategory>(_context);
            ProductSubCategories = new BaseRepo<ProductSubCategory>(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
            {
                try
                {
                    _transaction = await _context.Database.BeginTransactionAsync();

                }
                catch(Exception ex)
                {
                    var e = ex;
                    throw new Exception();
                }
            }
        }

        public async Task CommitAsync()
        {

            if (_transaction == null) return;

            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackAsync();
                throw; // إعادة رمي الخطأ ليتم التقاطه في الـ Handler
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
            
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

    }
}
