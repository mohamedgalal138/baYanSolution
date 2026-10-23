using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Commands.EditInventory
{
    public class EditInventoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditInventoryCommand, string>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;  
        public async Task<string> Handle(EditInventoryCommand request, CancellationToken cancellationToken)
        {
            var inventory = await _unitofwork.Inventories.GetAll()
                .FirstOrDefaultAsync(e => e.Id == request.Dto.Id , cancellationToken);

            if (inventory == null)
            {
                return "المخزن غير موجود";
            }

            try
            {
                inventory.Name = request.Dto.Name;
                inventory.Location = request.Dto.Location;
                await _unitofwork.SaveAsync();

                return "تم التعديل";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("فشل العمليه" , ex);
            }

        }
    }
}
