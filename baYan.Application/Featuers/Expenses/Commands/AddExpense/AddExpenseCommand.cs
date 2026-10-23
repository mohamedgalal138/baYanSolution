using baYan.Application.Featuers.Expenses.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.Commands.AddExpense
{
    public class AddExpenseCommand(AddExpenseDto model) : IRequest<int>
    {
        public AddExpenseDto _model = model;
    }
}
