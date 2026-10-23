using baYan.Application.Featuers.TransferBetweenInv.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.Commands.AddNew
{
    public record  AddTransferBInventoriesCommand(AddTransferBInventoriesDto Dto) : IRequest<(bool , int)>;
    
}
