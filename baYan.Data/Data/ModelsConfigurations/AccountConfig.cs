using baYan.Domain.Enums;
using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace baYan.Data.Data.ModelsConfigurations
{
    public class AccountConfig : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.ID);

            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a=> a.Code)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(e => e.FinancialStatements)
                   .HasConversion<string>();

            builder.Property(e=> e.IsSystemAccount)
                    .HasMaxLength(1)
                    .HasDefaultValue(true)
                    .IsRequired();

            builder.Property<bool>(e => e.IsPostable)
                   .HasMaxLength(1)
                   .IsRequired();

            builder.Property<bool>(e=> e.IsMainAccount)
                   .HasMaxLength(1)
                   .IsRequired();

            builder.Property(a => a.AccountType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(e=> e.Gategory)
                .HasConversion<string>()
                .IsRequired(false);

            builder.HasOne(e=> e.Parent)
                   .WithMany(e => e.Children)
                   .HasForeignKey(e => e.ParentId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(e => e.JournalEntryDetails)
                   .WithOne(e => e.Account)
                   .HasForeignKey(e => e.AccountId)
                   .IsRequired();


            builder.HasMany(e => e.LedgerAccounts)
                   .WithOne(e => e.Account)
                   .HasForeignKey(e => e.AccountId)
                   .IsRequired();


            builder.HasIndex(e => e.ID);

            builder.HasIndex(e => e.Code);

            builder.HasIndex(e=> e.Gategory);

            builder.HasIndex(e => e.Name);

            builder.HasData(new List<Account>
            {
                new Account{ ID = 1, Name = "اصول" , Code = "1" , ParentId = null , Level = 1, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين  , FinancialStatements = FinancialStatements.قائمة_المركز_المالى},
                new Account{ ID = 2, Name = "التزامات" , Code = "2" , ParentId = null, Level = 1, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن  , FinancialStatements = FinancialStatements.قائمة_المركز_المالى},
                new Account{ ID = 3, Name = "حقوق ملكية" , Code = "3" , ParentId = null , Level = 1, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن  , FinancialStatements = FinancialStatements.قائمة_المركز_المالى},
                new Account{ ID = 4, Name = "ايرادات" , Code = "4" , ParentId = null , Level = 1, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن  , FinancialStatements = FinancialStatements.قائمة_الدخل},
                new Account{ ID = 5, Name = "مصروفات" , Code = "5" , ParentId = null , Level = 1, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين  , FinancialStatements = FinancialStatements.قائمة_الدخل},

                new Account{ID = 6, Name = "اصول متداولة" , Code ="11" , ParentId = 1 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },
                new Account{ID = 7, Name = "اصول ثابتة" , Code ="12" , ParentId = 1 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },

                new Account{ID = 8, Name = "التزامات قصيرة الاجل" , Code ="21" , ParentId = 2 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن },
                new Account{ID = 9, Name = "التزامات طويلة الاجل" , Code ="22" , ParentId = 2 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن },

                new Account{ID = 10 , Name ="راس المال" , Code = "3001" , ParentId = 3 , Level = 2, IsMainAccount = false , IsPostable = true , AccountType = AccountType.دائن },
                new Account{ID = 11 , Name =" الارباح المحتجزة" , Code = "3002" , ParentId = 3 , Level = 2, IsMainAccount = false , IsPostable = true , AccountType = AccountType.دائن },

                new Account{ID = 12 , Name = "ايرادات النشاط" , Code = "41" , ParentId = 4 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن },
                new Account{ID = 13 , Name = "ايرادات اخري" , Code = "42" , ParentId = 4 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.دائن },

                new Account{ID = 14 , Name = "تكلفة المبيعات" , Code = "51" , ParentId = 5 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },
                new Account{ID = 15 , Name = "مصروفات عمومية و ادارية" , Code = "52" , ParentId = 5 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },
                new Account{ID = 16 , Name = "مصروفات تسويقية" , Code = "53" , ParentId = 5 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },
                new Account{ID = 17 , Name = "مصروفات اخري" , Code = "54" , ParentId = 5 , Level = 2, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين },

                new Account {ID = 18 , Name = "النقدية" , Code = "1101" , ParentId = 6 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين , Gategory = AccountsGategory.خزن},
                new Account {ID = 19 , Name = "البنوك" , Code = "1102" , ParentId = 6 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين , Gategory = AccountsGategory.بنوك},
                new Account {ID = 20 , Name = "العملاء" , Code = "1103" , ParentId = 6 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين , Gategory = AccountsGategory.عملاء},
                new Account {ID = 21 , Name = "ارصدة مدينة اخري" , Code = "1104" , ParentId = 6 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين},


                new Account{ID = 22 , Name = "اراضى" , Code = "1201" , ParentId = 7 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين},
                new Account{ID = 23 , Name = "مبانى" , Code = "1202" , ParentId = 7 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين},
                new Account{ID = 24 , Name = "اثاث" , Code = "1203" , ParentId = 7 , Level = 3, IsMainAccount = true , IsPostable = false , AccountType = AccountType.مدين},


                new Account{ID = 25 , Name = "موردين" , Code = "2101" , ParentId = 8 , Level = 3, IsMainAccount = true ,IsPostable = false , AccountType = AccountType.دائن , Gategory = AccountsGategory.موردين},
                new Account{ID = 26 , Name = "ارصدة دائنة اخري" , Code = "2102" , ParentId = 8 , Level = 3, IsMainAccount = true ,IsPostable = false , AccountType = AccountType.دائن},

            });

        }
    }
}
