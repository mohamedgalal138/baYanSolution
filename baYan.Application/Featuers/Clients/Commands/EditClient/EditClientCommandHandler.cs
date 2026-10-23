using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Clients.Commands.EditClient
{
    public class EditClientCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EditClientCommand , int>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        

        public async Task<int> Handle(EditClientCommand request, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdAsync(request.Client.Id.Value);
            if(client != null)
            {
                client.Name = request.Client.Name;
                client.Address = request.Client.Address;
                client.Creditlimit = request.Client.CreditLimte;
                client.IsActive = request.Client.IsActive;
                client.AccountNo = request.Client.AccountId;
            }

            await _unitOfWork.ClientPhones.GetAll().Where(e => e.ClientId == request.Client.Id).ExecuteDeleteAsync();

            //var phones = await _unitOfWork.ClientPhones.GetAll().Where(c => c.ClientId == request.Client.Id).ToListAsync();
            //if (phones.Any())
            //{
            //    foreach(var phone in phones)
            //    {
            //      await _unitOfWork.ClientPhones.Delete(phone);
            //    }
            //}

            foreach (var phone in request.Client.phoneNos)
            {
                await _unitOfWork.ClientPhones.AddAsync(new ClientPhones
                {
                    ClientId = request.Client.Id.Value,
                    Number = phone.Number
                });
            }


            await _unitOfWork.SaveAsync();

            return client.Id;
        }
    }
}
