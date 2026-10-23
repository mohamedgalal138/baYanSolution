using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Commands.EditInvoice
{
    public class EditInvoiceCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditInvoiceCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<int> Handle(EditInvoiceCommand request, CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.Invoices.GetByIdAsync(request._model.InvoiceId);
            if(model == null)
            {
                throw new Exception("Invoice Not Found");
            }
            model.Date = request._model.Date;
            model.ClientId = request._model.ClientId;
            model.Total = request._model.Total;
            model.Discount = request._model.Discount;
            model.Transfer = request._model.Transfer;

            var payments = await _unitOfWork.Payments.GetAll().Where(e => e.InvoiceId == request._model.InvoiceId).ToListAsync();

            if (model.Payments.Any())
            {
                foreach(var p in payments)
                {
                  p.ClientId = request._model.ClientId; 
                }
            }

            var Product = await _unitOfWork.InvoiceDetails.GetAll().Where(e => e.InvoiceId == request._model.InvoiceId).ToListAsync();
            var Deleted = Product.Where(e => !request._model.Products.Any(x => x.ProductId == e.ProductId)).ToList();

            var map = Product.ToDictionary(e => e.Id);

            foreach (var item in Deleted)
            {
                await _unitOfWork.InvoiceDetails.Delete(item);
            }

            foreach (var p in request._model.Products)
            {
                if (p.Id != 0 && map.TryGetValue(p.Id , out var x))
                {
                    x.ProductId = p.ProductId;
                    x.Quantity = p.Quantity;
                    x.Price = p.Price;
                }
                else
                {
                    await _unitOfWork.InvoiceDetails.AddAsync(new InvoiceDetails
                    {
                        Price = p.Price,
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        InvoiceId = request._model.InvoiceId,
                    });
                }
            }

            await _unitOfWork.SaveAsync();


            return model.Id;

        }
    }
}
