using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Commands.AddSupplier
{
    public class AddSupplierCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddSupplierCommand>
    {
        private readonly IUnitOfWork _unitOfwork = unitOfWork;

        public async Task Handle(AddSupplierCommand request, CancellationToken cancellationToken)
        {

            var SupplierAccount = await _unitOfwork.Accounts.GetAll()
                .Where(e => e.Gategory == AccountsGategory.موردين)
                    .Select(e => new
                    {
                        e.ID,
                        e.Code,
                        e.Children,
                        e.Level
                    })
                    .FirstOrDefaultAsync();

            var code = string.Empty;

            if (SupplierAccount?.Children != null && SupplierAccount.Children.Any())
            {
                var lastcode = int.Parse(SupplierAccount.Children.Last().Code);
                code = (lastcode + 1).ToString();
            }
            else
            {
                code = SupplierAccount?.Code + "001";
            }


            var NewAccount = new Account
            {
                AccountType = AccountType.دائن,
                IsMainAccount = false,
                Code = code,
                ParentId = SupplierAccount?.ID,
                IsPostable = true,
                IsSystemAccount = false,
                Name = request.model.Name,
                Level = SupplierAccount.Level + 1,

            };

            await _unitOfwork.Accounts.AddAsync(NewAccount);

            await _unitOfwork.SaveAsync();

            var Supplier = new Supplier
            {
                Name = request.model.Name,
                Address = request.model.Address,
                AccountNo = NewAccount.ID
            };

            await _unitOfwork.Suppliers.AddAsync(Supplier);

            foreach(var num in request.model.SupplierPhonsDtos)
            {
                await _unitOfwork.SupplierPhones.AddAsync(new SupplierPhones
                {
                    PhoneNumber = num.Number,
                    SupplierId = Supplier.Id
                });

            }

            await _unitOfwork.SaveAsync();


        }
    }
}
