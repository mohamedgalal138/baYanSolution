using baYan.Pages.SalesRefund.Add;
using baYan.Pages.SalesRefund.Index;
using baYan.Pages.SalesRefund.RefundView;
using baYan.ViewModel;

namespace baYan.IServices.SalesRefund
{
    public interface ISalesRefundServices
    {
        Task<PageResponse<SalesRefundIndexDto>> GetAll(int? Id , int? ClientId , DateTime? Date);
        Task<int> Create(AddSalesRefundDto dto);
        Task<RefundViewDto?> ViewRefund(int Id); 
    }
}
