using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Domain.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Treasury.Queries.GetTreasuryDetails
{
    public record GetTreasuryDetailsQuery(int Id) : IRequest<TreasuryDetailsDto>;
    
}
