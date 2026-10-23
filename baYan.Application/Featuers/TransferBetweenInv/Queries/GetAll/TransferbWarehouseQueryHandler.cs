using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.TransferBetweenInv.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.Queries.GetAll
{
    public class TransferbWarehouseQueryHandler
        (IUnitOfWork unitOfWork , IPagenationService<TransferbWarehouseIndexDto> pagenation) 
            : IRequestHandler<GetAllTransferbwarehouseQuery , PageResultResponse<TransferbWarehouseIndexDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<TransferbWarehouseIndexDto> pagenationService = pagenation;

        public async Task<PageResultResponse<TransferbWarehouseIndexDto>> Handle(GetAllTransferbwarehouseQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.TransferBetweenWarehouses.GetAll().AsQueryable().AsNoTracking();

            if(request.Id.HasValue)
                query = query.Where(e=> e.Id == request.Id);

            if (request.FromInv.HasValue)
                query = query.Where(e => e.FromWarhouseId == request.FromInv);

            if(request.ToInv.HasValue)
                query = query.Where(e=> e.ToWarhouseId == request.ToInv);

            if(request.Date.HasValue)
                query = query.Where(e=> e.Date == request.Date);

            if(request.BranchId.HasValue)
                query = query.Where(e=> e.BranchId == request.BranchId);

            var list = query.Select(e => new TransferbWarehouseIndexDto
            {
                Id = e.Id,
                FromInventoryName = e.FromInventory.Name,
                ToInventoryName = e.ToInventory.Name,
                Date = e.Date,
                IsAccepted = e.IsAccepted,
                BranchName = e.Branch.Name,

            });

            var pagelist = await pagenationService.Pagenation(list, 1, 25);

            return new PageResultResponse<TransferbWarehouseIndexDto>
            {
                model = list,
                ModelCount = await query.CountAsync(),
                Page = 1,
                PageSize = 25
            };
        }
    }
}
