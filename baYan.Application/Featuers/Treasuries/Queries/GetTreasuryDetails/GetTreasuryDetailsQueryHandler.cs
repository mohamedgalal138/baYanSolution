using baYan.Application.Featuers.Treasuries.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.Treasury.Queries.GetTreasuryDetails
{
    public class GetTreasuryDetailsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetTreasuryDetailsQuery,TreasuryDetailsDto>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<TreasuryDetailsDto> Handle(GetTreasuryDetailsQuery request, CancellationToken cancellationToken)
        {

            var details = await _unitOfWork.Treasuries.GetAll()
                .Where(e => e.Id == request.Id).Select(e => new TreasuryDetailsDto
                {
                    Id = e.Id,
                    details = e.TransActions.Select(s => new Details
                    {
                        Credit = s.Credit,
                        Debit = s.Debit,
                        date = s.Date,
                        Description = s.Statment,
                        RefId = s.RaferanceNo,
                        RefName = s.RaferanceType.ToString()
                    }).OrderByDescending(e=> e.date).ToList()
                }).FirstOrDefaultAsync();

            return details;

        }

    }
}
