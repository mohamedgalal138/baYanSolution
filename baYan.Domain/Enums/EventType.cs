using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Enums
{
    public enum  EventType
    {
        // --- موديول العملاء والمبيعات (Sales & Clients) ---
        InvoiceIssued = 1,       // إصدار فاتورة مبيعات
        InvoiceVoided,          // إلغاء فاتورة
        ClientPaymentReceived,  // استلام دفعة من عميل
        SalesRefundProcessed,   // مرتجع مبيعات
        ClientBalanceAdjusted,  // تعديل يدوي لرصيد عميل (تسوية)

        // --- موديول الموردين والمشتريات (Purchases & Suppliers) ---
        PurchaseOrderCreated,   // أمر شراء
        PurchaseReceived,       // استلام بضاعة (فاتورة شراء)
        SupplierPaymentSent,    // دفع مبلغ لمورد
        PurchaseRefundProcessed, // مرتجع مشتريات
        SupplierBalanceAdjusted, // تعديل يدوي لرصيد مورد

        // --- موديول الخزينة والبنك (Treasury & Finance) ---
        TreasuryDeposit,        // إيداع في الخزنة (داخلي أو رأس مال)
        TreasuryWithdrawal,     // سحب من الخزنة
        TreasuryTransfer,       // تحويل بين الخزائن أو البنوك
        ExpenseRecorded,        // تسجيل مصروف (كهرباء، إيجار، إلخ)
        RevenueRecorded,        // تسجيل إيراد متنوع

        // --- موديول المخزن (Inventory) ---
        StockIn,                // إضافة بضاعة للمخزن
        StockOut,               // صرف بضاعة من المخزن
        InventoryAdjustment,    // تسوية مخزنية (جرد)
        ProductPriceChanged,    // تغيير سعر منتج

        // --- موديول الحسابات العامة (General Ledger) ---
        JournalEntryCreated,    // قيد محاسبي يدوي
        FiscalYearClosed        // إغلاق سنة مالية



    }
}
