using baYan.Application.Common.Interfaces;
using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace baYan.Application.Featuers.Clients.Queries.GetAll
{
    public class GetAllClientsQueryHandler(IUnitOfWork unitOfWork, IPagenationService<GetAllClientsDto> agencyService) : IRequestHandler<GetAllClientsQuery, PageResultResponse<GetAllClientsDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPagenationService<GetAllClientsDto> _agencyService = agencyService;
        

        public async Task<PageResultResponse<GetAllClientsDto>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Clients.GetAll().AsQueryable().AsNoTracking();


            if (request.ClientId.HasValue)
                query = query.Where(e => e.Id == request.ClientId.Value);

            var filter = query.Select(c => new GetAllClientsDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Balance = c.Balance
            });

            var Clients = await _agencyService.Pagenation(filter, request.page, 20);


            return new PageResultResponse<GetAllClientsDto>
            {
                model = Clients,
                ModelCount = await query.CountAsync(),
                Page = request.page,
                PageSize = 20
            };
            
        }
    }
}
