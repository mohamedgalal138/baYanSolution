using baYan.Application.Featuers.Accounts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Commands.AddAccount
{
    public class AddAccountCommand(AddAccountDto model) : IRequest
    {
        public AddAccountDto _model = model;
    }
}
