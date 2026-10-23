using baYan.Application.Featuers.TransferBetweenInv.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.Queries.GetAll
{
    public record  GetAllTransferbwarehouseQuery
        (int? Id , DateTime? Date , int? FromInv , int? ToInv , int? BranchId) : IRequest<PageResultResponse<TransferbWarehouseIndexDto>>;
}
