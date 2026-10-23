using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Commands.EditSupplier
{
    public class EditSupplierCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditSupplierCommand, SupplierIndexDto>
    {
        private readonly IUnitOfWork _unitOfwork = unitOfWork;
        public async Task<SupplierIndexDto> Handle(EditSupplierCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfwork.Suppliers.GetAll().Where(e => e.Id == request.model.Id)
                .Select(s => new AddSupplierDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Address = s.Address,
                })
                .FirstOrDefaultAsync();

            if(model == null)
            {
                throw new Exception("هذا المورد غير موجود ...");
            }

            model.Name = request.model.Name;
            model.Address = request.model.Address;

            var phones = await _unitOfwork.SupplierPhones.GetAll().Where(e => e.SupplierId == request.model.Id)
                        .ToListAsync();

            foreach(var phone in phones)
            {
                await _unitOfwork.SupplierPhones.Delete(phone);
            }

            foreach(var phone in request.model.SupplierPhonsDtos)
            {
                await _unitOfwork.SupplierPhones.AddAsync(new SupplierPhones
                {
                    PhoneNumber = phone.ToString(),
                    SupplierId = request.model.Id,
                });
            }


            await _unitOfwork.SaveAsync();

            return new SupplierIndexDto
            {
                Id = model.Id,
                Name = model.Name,
                Balance = 1
            };

        }
    }
}
