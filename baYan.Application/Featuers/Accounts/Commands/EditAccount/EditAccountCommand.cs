using baYan.Application.Featuers.Accounts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Commands.EditAccount
{
    public record EditAccountCommand(AddAccountDto Dto) : IRequest;
    
}
