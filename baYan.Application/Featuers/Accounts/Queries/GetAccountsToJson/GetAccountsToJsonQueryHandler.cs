using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Queries.GetAccountsToJson
{
    public class GetAccountsToJsonQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAccountsToJsonQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetAccountsToJsonQuery request, CancellationToken cancellationToken)
        {
            var search = request.value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var model = await _unitOfWork.Accounts.GetAll()
                .Where(e=> e.IsPostable && (search.All(s=> e.Name.Contains(s)) || search.All(c=> e.Code.Contains(c))))
                .Select( a=> new
                {
                    a.ID,
                    a.Name,
                    a.Code
                }).ToListAsync(cancellationToken);

            return model;
        }
    }
}
