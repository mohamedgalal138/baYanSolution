using baYan.Application.Featuers.Inventories.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Commands.EditInventory
{
    public record  EditInventoryCommand(AddInventoryDto Dto) : IRequest<string>;
}
