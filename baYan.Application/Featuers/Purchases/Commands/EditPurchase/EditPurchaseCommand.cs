using baYan.Application.Featuers.Purchases.Commands.AddPurchase;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Purchases.Commands.EditPurchase
{
    public record EditPurchaseCommand(AddPurchaseDto model): IRequest<int>;
}
