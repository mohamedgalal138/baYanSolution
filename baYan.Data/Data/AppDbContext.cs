using baYan.Data.Common;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;


namespace baYan.Data.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
       // private readonly IPublisher _publisher;
        public DbSet<EventStore> EventStores { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<InvoiceDetails> InvoiceDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Treasury> Treasuries { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Refund> Refunds { get; set; }
        public DbSet<RefundDetelis> RefundDetelises { get; set; }
        public DbSet<ClienttTransactions> ClientTransactions { get; set; }
        public DbSet<SupplierTransActions> SupplierTransActions { get; set; }
        public DbSet<TreasuryTransActions> TreasuryTransActions { get; set; }
        public DbSet<ProductsLog> ProductsLogs { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetails> PurchaseDetails { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<SupplierPayments> SupplierPayments { get; set; }
        public DbSet<RefundPurchase> RefundPurchases { get; set; }
        public DbSet<RefundPurchaseDetails> RefundPurchaseDetails { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<JournalEntryDetails> JournalEntryDetails { get; set; }
        public DbSet<LedgerAccount> Ledgeraccounts { get; set; }
        public DbSet<ClientPhones> ClientPhones { get; set; }
        public DbSet<SupplierPhones> SupplierPhones { get; set; }
        public DbSet<Inventory> inventories { get; set; }
        public DbSet<InventoryProduct> inventoryProducts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Pos> Pos { get; set; }
        public DbSet<CashClient> CashClients { get; set; }
        public DbSet<PosPayment> PosPayments { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options ) : base(options)
        {
          //  _publisher = publisher; 
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder); 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            var UserId = "12345678910";
            var RoleId = "01987654321";


            modelBuilder.Entity<AppUser>(e =>
            {
                e.ToTable("AppUsers");

                e.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(150);

                e.Property(e => e.JobTitle)
                      .HasMaxLength(100)
                      .IsRequired();

                e.HasData(new AppUser 
                {   Id = UserId ,
                    UserName = "admin@gmail.com" ,
                    NormalizedUserName = "ADMIN@GMAIL.COM",
                    Email ="admin@gmail.com",
                    NormalizedEmail = "ADMIN@GMAIL.COM",
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    FullName = "Mohamed Galal",
                    JobTitle = "KeyUser",
                    PasswordHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), "12345")
                });
            });

            modelBuilder.Entity<IdentityRole>( e=>
            {
                e.ToTable("AppRoles");

                e.Property(r => r.Name)
                      .HasMaxLength(100)
                      .IsRequired();
                e.Property(e=> e.NormalizedName)
                      .HasMaxLength(100)
                      .IsRequired();

                e.HasData(new IdentityRole                
                {
                    Id = RoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                });

            });

            modelBuilder.Entity<IdentityUserRole<string>>(e=>
            {
                e.ToTable("AppUserRoles");

                 e.HasData(new IdentityUserRole<string>
                 {
                    UserId = UserId, 
                    RoleId = RoleId,
                  
                 });

            });

            modelBuilder.Entity<IdentityUserClaim<string>>(e=>
            {
                e.ToTable("AppUserClaims");

                 e.HasData(new List<IdentityUserClaim<string>>
                 {
                    new IdentityUserClaim<string>
                    {
                        Id = 1,
                        UserId = UserId,
                        ClaimType = "Id",
                        ClaimValue = UserId
                    },
                    new IdentityUserClaim<string>
                    {
                        Id = 2,
                        UserId = UserId,
                        ClaimType = "FullName",
                        ClaimValue = "Mohamed Galal"
                    },
                    new IdentityUserClaim<string>
                    {
                        Id = 3,
                        UserId = UserId,
                        ClaimType = "JobTitle",
                        ClaimValue = "KeyUser"
                    }
                 });
                 
            });

            modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("AppUserLogins");
            modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("AppRoleClaims");
            modelBuilder.Entity<IdentityUserToken<string>>().ToTable("AppUserTokens");

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);


             modelBuilder.Entity<EventStore>()
                        .Property(e => e.EventType)
                        .HasConversion<string>();

             modelBuilder.Entity<PaymentMethod>().HasQueryFilter(p => !p.IsSystem);

             modelBuilder.Entity<Treasury>().HasQueryFilter(t => !t.bySystem);



        }

        //public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        //{
        //    var domainEntities = ChangeTracker.Entries<BaseEntity>()
        //    .Where(x => x.Entity.DomainEvents.Any())
        //    .Select(x => x.Entity)
        //    .ToList();

        //    var domainEvents = domainEntities.SelectMany(x => x.DomainEvents).ToList();

        //    domainEntities.ForEach(entity => entity.ClearDomainEvents());

        //    // 2. احفظ التغييرات في الـ Database أولاً
        //    var result = await base.SaveChangesAsync(cancellationToken);

        //    // 3. ابعت الـ Events للـ MediatR عشان الـ Handlers يشتغلوا
        //    foreach (var domainEvent in domainEvents)
        //    {
        //      //  await _publisher.Publish(domainEvent, cancellationToken);
        //    }

        //    domainEntities.ForEach(entity => entity.ClearDomainEvents());


        //    // 4. فضي الـ Events عشان ميتكرروش

        //    return result;
        //}

        //public override ChangeTracker ChangeTracker => base.ChangeTracker;
    }



    
}
