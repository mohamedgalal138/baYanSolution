using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Purchases.DTOs;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.Purchases.Queries.GetAll
{
    public class GetAllPurchaseQueryHandler(IUnitOfWork unitOfWork , IPagenationService<PurchaseDto> pagenationService) : IRequestHandler<GetAllPurchaseQuery , PageResultResponse<PurchaseDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<PurchaseDto> _pagenationService = pagenationService;

        public async Task<PageResultResponse<PurchaseDto>> Handle(GetAllPurchaseQuery request, CancellationToken cancellationToken)
        {
            var purchase = _unitOfWork.Purchases.GetAll().OrderByDescending(e=> e.Date)
                .AsNoTracking();

            if (request.supplierid.HasValue)
                purchase = purchase.Where(p => p.SupplierId == request.supplierid.Value);

            if (request.purchaseid.HasValue )
             purchase = purchase.Where(p => p.Id == request.purchaseid.Value);

            if (request.date.HasValue)
                purchase = purchase.Where(p => p.Date == request.date.Value);

            var Filter = purchase.Select(e=> new PurchaseDto
            {
                Id = e.Id,
                BranchName = e.Branch.Name,
                CreatedAt = e.CreatedAt,
                Date = e.Date,
                Discount = (decimal?)e.Discount,
                InventoryName = e.Inventory.Name,
                SupplierName = e.Supplier.Name,
                Total = (decimal)e.Total,
                UserName = e.AppUser.FullName,
            }).AsQueryable();
           

            var model = await _pagenationService.Pagenation(Filter, 1, 25);

            var Ruslt = new PageResultResponse<PurchaseDto>
            {
                model = model,
                ModelCount = await purchase.CountAsync(),
                Page = 1,
                PageSize = 25
            };

            return Ruslt;

        }
    }
}
