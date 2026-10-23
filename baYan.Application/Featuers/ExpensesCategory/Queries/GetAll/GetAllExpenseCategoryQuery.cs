using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.GetAll
{
    public record GetAllExpenseCategoryQuery : IRequest<IEnumerable<ExpenseCategory>>;
}
