using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Queries.GetAll
{
    public class GetAllAccountsQuery : IRequest<List<Account>>
    {
    }
}
