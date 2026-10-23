using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Products.Queries.GetProductView
{
    public class GetProductLogsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductLogsQuery, ProductLogDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
        public async Task<ProductLogDTO> Handle(GetProductLogsQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Products.GetAll().Where(p => p.Id == request.ProductId)
                    .Select( p => new ProductLogDTO()
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        code = p.Code,
                        StockQuantity = p.ProductsLogs.Sum(e=> e.QuantityChanged),
                        
                        InventoryBalanes = p.InventoryProducts.Select(e=> new InventoryBalane
                        {
                            InventoryName = e.Inventory.Name,
                            ProductBalance = e.Quantity

                        }).ToList(),

                        ProductsLogs = p.ProductsLogs.Select(l => new ProductLog
                        {
                            Action = l.Action.ToString(),
                            Date = l.Date,
                            QuantityChanged = l.QuantityChanged,
                            RaferanceNo = l.RaferanceNo,
                            InventoryName = l.Inventory.Name
                        }).ToList()

                    }).FirstOrDefaultAsync();

            return model!;
        }


    }
}
