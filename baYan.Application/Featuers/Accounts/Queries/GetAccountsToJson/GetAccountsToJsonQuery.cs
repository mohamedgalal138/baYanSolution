using MediatR;

namespace baYan.Application.Featuers.Accounts.Queries.GetAccountsToJson
{
    public record GetAccountsToJsonQuery(string value , CancellationToken Token) : IRequest<object>;
}
