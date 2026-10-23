using baYan.Application.Featuers.Invoices.Commands.AddInvoice;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Queries.GetInvoicebyId
{
    public class GetInvoicebyIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetInvoicebyIdQuery , AddInvoiceDto?>
    {
        private readonly IUnitOfWork _unitofwork = unitOfWork;

        public async Task<AddInvoiceDto?> Handle(GetInvoicebyIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _unitofwork.Invoices.GetAll().Where(e => e.Id == request.Id).Select(i => new AddInvoiceDto()
            {
                ClientId = i.ClientId,
                ClientName = i.Client.Name,
                Date = i.Date,
                Discount = (decimal?)i.Discount,
                Id = i.Id,
                TotalAmount = (decimal)i.Total,
                Transfer = (decimal?)i.Transfer,
                 Branch = new LookUpDTO { Id = i.BranchId , Name = i.Branch.Name},
                 Inventory = new LookUpDTO { Id = i.InventoryId , Name = i.Inventory.Name },
                 Notes = i.Comment,
                 UserId = i.UserId,
                Products = i.InvoiceDetails.Select(e=> new InvoiceProductViewModel()
                {
                    Id = e.Id,
                    ProductId = e.ProductId,
                    ProductCode = e.Product.Code,
                    ProductName = e.Product.Name,
                    Quantity = e.Quantity,
                    Price = e.Price
                }).ToList()

            }).FirstOrDefaultAsync();

            return model;


        }
    }
}
