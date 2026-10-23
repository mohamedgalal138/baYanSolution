using baYan.Application.Featuers.ExpensesCategory.DTO;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Commands.EditExpenseCategory
{
    public record  EditExpenseCategoryCommand(AddExCategoryDto model) : IRequest;
    
    
}
