using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.POS.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.POS.Queries.GetAll
{
    public class GetAllPosQueryHandler(IUnitOfWork unitOfWork , IPagenationService<PosIndexDto> pagenation) : IRequestHandler<GetAllPosQuery, PageResultResponse<PosIndexDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<PosIndexDto> _pagenation = pagenation;
       public async Task<PageResultResponse<PosIndexDto>>Handle(GetAllPosQuery request, CancellationToken cancellationToken)
        {
            var Query = _unitOfWork.Pos.GetAll().OrderByDescending(e=> e.Id).AsQueryable().AsNoTracking();

            if (request.PosId.HasValue)
                Query = Query.Where(x => x.Id == request.PosId.Value);

            if (request.Date.HasValue)
            {
                Query = Query.Where(x => x.Date == request.Date);

            }

            if (request.ClientId.HasValue)
                Query = Query.Where(x => x.ClientId == request.ClientId.Value);

            if (request.BranchId.HasValue)
                Query = Query.Where(x => x.BranchId == request.BranchId.Value);

            if (request.TreasuryId.HasValue)
                Query = Query.Where(x => x.Payments.Any(e => e.TreasuryId == request.TreasuryId.Value));

            if (request.InventoryId.HasValue)
                Query = Query.Where(x => x.InventoryId == request.InventoryId.Value);

            var Model = Query.Select(x => new PosIndexDto
            {
                Id = x.Id,
                Date = x.Date,
                Time = x.Time,
                BranchName = x.Branch.Name,
                UserName = x.User.UserName,
                ClientName = x.CashClient.Name,
                InventoryName = x.Inventory.Name,
                TreasuryName = x.Payments.FirstOrDefault().Treasury.Name,
                Total = x.Total
            });

            var PageResult =  await _pagenation.Pagenation(Model, 1, 25);

            return new PageResultResponse<PosIndexDto>
            {
                model = PageResult,
                ModelCount = await Model.CountAsync(),
                Page = 1,
                PageSize = 25,
            };
        }
    }
}
