using baYan.Application.Featuers.POS.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.POS.Queries.GetAll
{
    public record GetAllPosQuery
        (int? PosId, DateOnly? Date, int? ClientId, int? BranchId, int? TreasuryId, int? InventoryId) 
                : IRequest<PageResultResponse<PosIndexDto>>;
}
