using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetAllToJson
{
    public class GetSupplierToJsonQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierToJsonQuery, object>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<object> Handle(GetSupplierToJsonQuery request, CancellationToken cancellationToken)
        {
            var search = request.value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var supplier = await _unitOfWork.Suppliers.GetAll()
            .Where(p => search.All(s=> p.Name.Contains(s)))
                .Select(s => new { s.Id, s.Name , }).ToListAsync();

            return supplier;
        }
    }
}
