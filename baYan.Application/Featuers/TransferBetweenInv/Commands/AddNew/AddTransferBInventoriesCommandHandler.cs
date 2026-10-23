using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using baYan.Domain.Models.ReadModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.TransferBetweenInv.Commands.AddNew
{
    public class AddTransferBInventoriesCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddTransferBInventoriesCommand , (bool , int)>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<(bool, int)> Handle(AddTransferBInventoriesCommand request, CancellationToken cancellationToken)
        {
            var model = new TransferBetweenWarehouses
            {
                Date = request.Dto.Date,
                UserId = request.Dto.UserId,
                FromWarhouseId = request.Dto.FromInventory.Id,
                ToWarhouseId = request.Dto.ToInventory.Id,
                BranchId = request.Dto.Branch.Id,
                IsAccepted = false,
                
            };

            try
            {
                await _unitOfWork.TransferBetweenWarehouses.AddAsync(model);

                await _unitOfWork.SaveAsync();


                foreach(var p in request.Dto.Products)
                {

                    await _unitOfWork.TransferBetweenWarehousesDetails.AddAsync(new TransferBetweenWarehousesDetails
                    {
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        TransferId = model.Id
                    });

                    var product = await _unitOfWork.InventoryProducts.GetAll()
                        .FirstOrDefaultAsync(e => e.InventoryId == model.FromWarhouseId && e.ProductId == p.ProductId);

                    if(product == null)
                    {
                        await _unitOfWork.InventoryProducts.AddAsync(new InventoryProduct
                        {
                            InventoryId = model.FromWarhouseId,
                            ProductId = p.ProductId,
                            Quantity = -p.Quantity
                        });
                    }
                    else
                    {
                        product.Quantity -= p.Quantity;
                    }

                    await _unitOfWork.ProductLogs.AddAsync(new ProductsLog
                    {
                        Action = Domain.Enums.ProductActions.تحويل_داخلى,
                        InventoryId = model.FromWarhouseId,
                        ProductId = p.ProductId,
                        Date = model.Date,
                        QuantityChanged =-p.Quantity,
                        RaferanceNo = model.Id
                    });


                }

                await _unitOfWork.SaveAsync();

            }
            catch(Exception ex)  
            {
                return (false, 0);
            }

            return (true, model.Id);
        }
    }
}
