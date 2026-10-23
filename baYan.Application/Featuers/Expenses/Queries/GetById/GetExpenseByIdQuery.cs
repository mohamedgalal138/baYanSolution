using baYan.Application.Featuers.Expenses.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Queries.GetById
{
    public class GetExpenseByIdQuery(int id) : IRequest<ExpensesDto>
    {
        public int Id = id;
    }
}
