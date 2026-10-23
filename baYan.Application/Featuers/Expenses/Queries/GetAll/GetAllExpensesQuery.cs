using baYan.Application.Featuers.Expenses.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Queries.GetAll
{
    public record GetAllExpensesQuery(int? Id, DateTime? Date, int? TreasuryId, int? CategoryId) :
        IRequest<PageResultResponse<ExpensesDto>>;
}
