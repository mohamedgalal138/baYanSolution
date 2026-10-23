using baYan.Domain.Enums;

namespace baYan.Application.Common.Services
{
    public static class HelperServices
    {
        public static int GetInventoryQuantitySign(ProductActions actions)
        {
            return actions switch
            {

                ProductActions.فاتورة_بيع => -1,
                ProductActions.نقاط_البيع => -1,
                ProductActions.مرتجع_شراء => -1,

                ProductActions.اذن_استلام => 1,
                ProductActions.فاتوره_شراء => 1,
                ProductActions.مرتجع_بيع => 1,
                ProductActions.مرتجع_نقاط_البيع => 1,

                _ => 0

            };
        }

        public static ( double? Credit, double? Debit) GetTreasuryTransactions(TreasuryTransactionType type , double Amount)
        {
            double? Credit;
            double? Debit;
            return type switch
            {
                TreasuryTransactionType.تحصيل_عملاء => (Credit = Amount , Debit = null),
                TreasuryTransactionType.مبيعات_كاشير => (Credit = Amount, Debit = null),
                TreasuryTransactionType.مرتجع_مبيعات => (Debit = Amount, Credit = null),
                TreasuryTransactionType.دفعات_موردين =>( Debit = Amount, Credit = null),
                TreasuryTransactionType.مرتجع_كاشير => (Debit = Amount, Credit = null),

               _=> (null , null)
            };

        }

        public static double GetClientBalanceSign(AccountTransactionType type)
        {

            return type switch {

                AccountTransactionType.فاتورة =>   1,
                AccountTransactionType.عمليه_دفع =>  -1,
                AccountTransactionType.مرتجع =>  -1,
            };

        }

        public static (double? Credit, double? Debit) GetClientTransaction(AccountTransactionType Type , double Amount)
        {
            double? Credit;
            double? Debit;
            return Type switch
            {
                AccountTransactionType.فاتورة => (Credit = Amount , Debit = null),
                AccountTransactionType.مرتجع => (Credit = null , Debit = Amount),
                AccountTransactionType.عمليه_دفع => (Credit = null , Debit = Amount),

            };
        }

    }
}
