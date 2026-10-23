using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.GetById
{
    public record GetExpenseCategoryQuery(int id) : IRequest<ExpenseCategory>
    {
        public int Id  =id;
       
    }

}



