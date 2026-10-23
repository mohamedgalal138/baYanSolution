using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Commands.AddTreasury
{
    public record AddTreasuryCommand(AddTreasuryDto Dto) : IRequest<bool>;
    
}
