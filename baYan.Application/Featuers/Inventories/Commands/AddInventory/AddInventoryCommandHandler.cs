using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Inventories.Commands.AddInventory
{
    public class AddInventoryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddInventoryCommand, string>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;

        public async Task<string> Handle(AddInventoryCommand request, CancellationToken cancellationToken)
        {

            try
            {
                await _unitofwork.Inventories.AddAsync(new Inventory
                {
                    Name = request.InventoryDto.Name,
                    Location = request.InventoryDto.Location,
                    
                });

                await _unitofwork.SaveAsync();

                return "تم بنجاح";

            }
            catch (Exception)
            {
                throw new InvalidOperationException($"هذا المخزن موجود بالفعل");

            }
        }
    }
}
