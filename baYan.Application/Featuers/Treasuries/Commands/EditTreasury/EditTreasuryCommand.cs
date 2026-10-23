using baYan.Application.Featuers.Treasuries.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Commands.EditTreasury
{
    public record EditTreasuryCommand(AddTreasuryDto dto) : IRequest<bool>;
}
