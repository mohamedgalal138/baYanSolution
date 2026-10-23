using baYan.Application.Featuers.Clients.DTO;
using baYan.Domain.DTO;
using MediatR;


namespace baYan.Application.Featuers.Clients.Queries.GetAll
{
    public record GetAllClientsQuery(int? ClientId , int page) : IRequest<PageResultResponse<GetAllClientsDto>>;
    
}
