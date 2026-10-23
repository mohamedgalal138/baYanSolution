using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.ExpensesCategory.Queries.Lookup
{
    public record ExCategoryLookUpQuery : IRequest<List<LookUpDTO>>;
}
