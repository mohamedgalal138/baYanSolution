using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Queries.GetAll
{
    public class GetAllAccountsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllAccountsQuery , List<Account>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<Account>> Handle(GetAllAccountsQuery request, CancellationToken cancellationToken)
        {


            var AccountList = await _unitOfWork.Accounts.GetAll().AsNoTracking().ToListAsync();

            var AccountDic = AccountList.ToDictionary(e => e.ID);

            var MainAccounts = new List<Account>();

            foreach(var account in AccountList)
            {
                if(account.ParentId == null)
                {
                    MainAccounts.Add(account);
                }
                else
                {

                    if(AccountDic.TryGetValue(account.ParentId.Value , out var parent))
                    {
                        parent.Children??= new List<Account>();
                        parent.Children.Add(account);
                    }
                }
            }
            
            return MainAccounts;
        }
    }
}
