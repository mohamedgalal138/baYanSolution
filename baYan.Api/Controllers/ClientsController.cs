using baYan.Application.Featuers.Clients.Commands.AddClient;
using baYan.Application.Featuers.Clients.Commands.EditClient;
using baYan.Application.Featuers.Clients.DTO;
using baYan.Application.Featuers.Clients.Queries.GetAll;
using baYan.Application.Featuers.Clients.Queries.GetById;
using baYan.Application.Featuers.Clients.Queries.GetClientbyIdToJson;
using baYan.Application.Featuers.Clients.Queries.GetClientInvoices;
using baYan.Application.Featuers.Clients.Queries.GetClientPayments;
using baYan.Application.Featuers.Clients.Queries.GetClientProfile;
using baYan.Application.Featuers.Clients.Queries.GetClientToJson;
using baYan.Application.Featuers.Clients.Queries.GetClientTransactions;
using baYan.Application.Featuers.Clients.Queries.GetRefunds;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController(IMediator mediator) : ControllerBase
    {

        private readonly IMediator _mediator = mediator;



        [HttpGet]
        public async Task<IActionResult> Index(int? ClientId)
        {
            var model = await _mediator.Send(new GetAllClientsQuery(ClientId, 1));

            return Ok(model);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddClientDto client)
        {
            
            if (client.Id.HasValue)
            {
                var ClientId = await _mediator.Send(new EditClientCommand(client));

                return Ok(ClientId);
            }
            else
            {
                var Result = await _mediator.Send(new AddClientCommand(client));
                if (!Result) return BadRequest();

                return Ok(Result);

            }



        }


        [HttpGet("GetbyId/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetClientByIdQuery(id));
            return Ok(model);
        }

        [HttpGet("GetClientbyId/{id:int}")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var model = await _mediator.Send(new GetClientbyIdToJsonQuery(id));

            return Ok(model);
        }


        [HttpGet("View/{id:int}")]
        public async Task<IActionResult> ViewClient(int id)
        {

            var model = await _mediator.Send(new GetClientProfileQuery(id));

            return Ok(model);

        }


        [HttpGet("ClientInvoices")]
        public async Task<IActionResult> GetClientInvoices(int Id , bool Unpaid)
        {
            var Invoices = await _mediator.Send(new GetClientInvoicesQuery(Id , Unpaid));

            return Ok(Invoices);
        }


        [HttpGet("ClientPayments/{id:int}")]
        public async Task<IActionResult> GetClientPayments(int id)
        {
            var model = await _mediator.Send(new GetClientPaymentsQuery(id));
            return Ok(model);
        }


        [HttpGet("Transactions/{id:int}")]
        public async Task<IActionResult> GetClientTransactions(int id)
        {
            var model = await _mediator.Send(new GetClientTransactionsQuery(id));

            return Ok(model);
        }


        [HttpGet("ClientRefunds/{id:int}")]
        public async Task<IActionResult> GetRefunds(int id)
        {
            var model = await _mediator.Send(new GetClientRefundsQuery(id));

            return Ok(model);
        }


        [HttpGet("GetClients")]
        public async Task<IActionResult> GetClients(string value, CancellationToken cancellationToken)
        {
            var model = await _mediator.Send(new GetClientToJsonQuery(value, cancellationToken));

            return Ok(model);
        }
    }
}
