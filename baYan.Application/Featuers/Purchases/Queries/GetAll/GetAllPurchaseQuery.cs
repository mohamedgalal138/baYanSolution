using baYan.Application.Featuers.Purchases.DTOs;
using baYan.Domain.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Queries.GetAll
{
    public record GetAllPurchaseQuery(int? purchaseid, DateTime? date, int? supplierid) : IRequest<PageResultResponse<PurchaseDto>>;
}
