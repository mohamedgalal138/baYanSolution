using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace baYan.Application.Featuers.Clients.Commands.AddClient
{
    public class AddClientCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddClientCommand , bool>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        

        public async Task<bool> Handle(AddClientCommand request, CancellationToken cancellationToken)
        {
            var clientAccount = await _unitOfWork.Accounts.GetAll().Where(e=> e.Gategory == AccountsGategory.عملاء)
                                .Select(e=> new
                                {
                                    e.ID,
                                    e.Code,
                                    e.Children,
                                    e.Level
                                })
                                .FirstOrDefaultAsync();

            var code = string.Empty;

            if (clientAccount?.Children != null && clientAccount.Children.Any())
            {
               var lastcode = int.Parse( clientAccount.Children.Last().Code);
                code = (lastcode + 1).ToString();
            }
            else
            {
                code = clientAccount?.Code + "001";
            }


            var client = await _unitOfWork.Clients.AddAsync(new Client
            {
                Name = request.Client.Name,
                AccountNo = request.Client.AccountId,
                Code = code,
                Address = request.Client.Address,
                Creditlimit = request.Client.CreditLimte,
                IsActive = request.Client.IsActive,
            });

            await _unitOfWork.SaveAsync();  

            foreach (var phone in request.Client.phoneNos)
            {
                await _unitOfWork.ClientPhones.AddAsync(new ClientPhones
                {
                    Number = phone.Number,
                    ClientId = client.Id
                });
            }

            await _unitOfWork.SaveAsync();


            return true;


        }
    }
}
