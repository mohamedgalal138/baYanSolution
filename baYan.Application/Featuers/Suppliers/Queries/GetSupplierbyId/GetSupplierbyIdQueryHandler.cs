using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetSupplierbyId
{
    public class GetSupplierbyIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierbyIdQuery , Supplier?>
    {
        private readonly IUnitOfWork _unitOfwork = unitOfWork;

        public async Task<Supplier?> Handle(GetSupplierbyIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfwork.Suppliers.GetByIdAsync(request.Id);

            if(model == null)
            {

                throw new Exception("هذا المورد غير موجود....");

            }

            return model;

        }
    }
}
