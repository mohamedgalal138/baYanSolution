using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.Commands.AddAccount
{
    public class AddAccountCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddAccountCommand>
    {
        public IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(AddAccountCommand request, CancellationToken cancellationToken)
        {
            bool Main = false;
            bool Post = true;

            if(request._model.IsMainAccount == 1)
            {
                Main = true;
                Post = false;
            }
            
         var NewAccount =  await _unitOfWork.Accounts.AddAsync(new Account() { 

                 AccountType = request._model.AccountType,
                 Name = request._model.Name,
                 Code = request._model.Code,
                 IsPostable = Post,
                 ParentId = request._model.ParentId,
                 IsMainAccount = Main, 
                 Gategory = request._model.Category,
            });
            await _unitOfWork.SaveAsync();

            if (request._model.IsMainAccount == 2)
            {
                switch (request._model.Category)
                {
                    case AccountsGategory.خزن:
                        await _unitOfWork.Treasuries.AddAsync(new Domain.Models.Treasury
                        {
                            Name = request._model.Name,
                        });
                        break;

                    case AccountsGategory.بنوك:
                        break;

                    case AccountsGategory.عملاء:
                        await _unitOfWork.Clients.AddAsync(new Client
                        {
                            Name = NewAccount.Name,
                            AccountNo = NewAccount.ID,
                        });
                        break;

                    case AccountsGategory.موردين:
                        await _unitOfWork.Suppliers.AddAsync(new Supplier
                        {
                            Name = NewAccount.Name,
                            AccountNo = NewAccount.ID
                        });
                        break;


                }

            }
            await _unitOfWork.SaveAsync();


        }
    }
}
