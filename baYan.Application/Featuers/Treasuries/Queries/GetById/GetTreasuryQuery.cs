using baYan.Application.Featuers.Treasuries.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Queries.GetById
{
    public record  GetTreasuryQuery(int Id) : IRequest<AddTreasuryDto?>;
    
}
