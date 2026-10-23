using baYan.Pages.Purchase.AddPurchase;
using baYan.Pages.Purchase.IndexPurchase;
using baYan.Pages.Purchase.ViewPurchase;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Purchases
{
    public interface IPurchaseServices
    {
        Task<PageResponse<PurchaseIndexDto>> GetAll(int? PurchaseId , DateTime? Date , int? SupplierId);
        Task<(bool isSucces,int Id)> Create(PurchaseDto dto);
        Task<PurchaseDto?> GetbyId(int Id);
        Task<ViewPurchaseDto?>PurchaseView(int  Id);
    }
}
