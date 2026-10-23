using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.SalesRefund.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.SalesRefund.Queries.GetAll
{
    public class GetAllRefundsQueryHandler(IUnitOfWork unitOfWork , IPagenationService<RefundIndexDto> service) : IRequestHandler<GetAllRefundsQuery , PageResultResponse<RefundIndexDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<RefundIndexDto> _service = service;

        public async Task<PageResultResponse<RefundIndexDto>> Handle(GetAllRefundsQuery request, CancellationToken cancellationToken)
        {
            var Query = _unitOfWork.Refunds.GetAll().AsNoTracking().AsQueryable();

            if(request.Id.HasValue)
                Query = Query.Where(e=> e.Id == request.Id);


            if(request.ClientId.HasValue)
                Query = Query.Where(e=> e.ClientId == request.ClientId);


            if (request.Date.HasValue)
                Query = Query.Where(e=> e.Date == request.Date);

            var Filter = Query.Select(e => new RefundIndexDto
            {
                BranchName = e.Branch.Name,
                ClientName = e.Client.Name,
                Date = e.Date,
                Id = e.Id,
                InventoryName = e.Invoice.Inventory.Name,
                InvoiceId = e.InvoiceId,
                Total = e.Total
            });

            var model = await _service.Pagenation(Filter, 1, 25);

            return new PageResultResponse<RefundIndexDto>
            {
                model = model,
                ModelCount = await Query.CountAsync(),
                Page = 1,
                PageSize = 25
            };

        }
    }
}
