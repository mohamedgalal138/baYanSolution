using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Commands.DeleteExpense
{
    public class DeleteExpenseCommand(int id) : IRequest<string>
    {
        public int Id = id;
    }
}
