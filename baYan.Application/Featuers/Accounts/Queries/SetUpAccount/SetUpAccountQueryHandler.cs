using baYan.Application.Featuers.Accounts.DTOs;
using baYan.Domain.Interfaces;
using baYan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using baYan.Domain.Models;


namespace baYan.Application.Featuers.Accounts.Queries.SetUpAccount
{
    public class SetUpAccountQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<SetUpAccountQuery, AddAccountDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AddAccountDto> Handle(SetUpAccountQuery request, CancellationToken cancellationToken)
        {

            var Parent = await _unitOfWork.Accounts.GetAll()
                .Where(e => e.ID == request.parentid)
                .Select(c => new Account()
                {
                    Children = c.Children,
                    Code = c.Code,
                    AccountType = c.AccountType,
                    Name = c.Name,
                    ParentId = c.ParentId,
                    Parent = c.Parent,
                    Gategory = c.Gategory
                })
                .FirstOrDefaultAsync();

            var code = string.Empty;

            if (Parent?.Children != null && Parent.Children.Any())
            {
                var lastcode = Parent.Children.LastOrDefault().Code;
                code = (int.Parse(lastcode) + 1).ToString();
            }
            else
            {
                code = Parent.Code + "001";
            }

            var model = new AddAccountDto()
            {
                AccountType = Parent.AccountType,
                ParentId = request.parentid,
                Code = code,
                ParentAcount = Parent.Name,
                GrandAcount = Parent.Parent?.Name,
                ParentCode = Parent.Code,
                Category = Parent.Gategory
            };

            return model;

        }
    }
}
