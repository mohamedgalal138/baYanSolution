using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Queries.GetbyId
{
    public class GetSupplierbyIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierbyIdQuery, AddSupplierDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddSupplierDto> Handle(GetSupplierbyIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Suppliers.GetAll().Where(e => e.Id == request.Id)
                    .Select(s=>  new AddSupplierDto
                    {
                        Id = s.Id,
                        Address = s.Address,
                        Name = s.Name,
                        SupplierPhonsDtos = s.Phones.Select(e=> new SupplierPhonsDto { Number = e.PhoneNumber}).ToList()
                    })
                    .FirstOrDefaultAsync();
            

            return model;
        }
    }
}
