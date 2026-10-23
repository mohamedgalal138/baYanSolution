using baYan.Application.Featuers.Clients.DTO;
using MediatR;


namespace baYan.Application.Featuers.Clients.Commands.AddClient
{
    public record AddClientCommand(AddClientDto Client) : IRequest<bool>;
}
