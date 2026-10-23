using baYan.Application.Featuers.Suppliers.Commands.AddSupplier;
using baYan.Application.Featuers.Suppliers.Commands.EditSupplier;
using baYan.Application.Featuers.Suppliers.Dto;
using baYan.Application.Featuers.Suppliers.Queries.GetAll;
using baYan.Application.Featuers.Suppliers.Queries.GetAllToJson;
using baYan.Application.Featuers.Suppliers.Queries.GetInvoices;
using baYan.Application.Featuers.Suppliers.Queries.GetPayments;
using baYan.Application.Featuers.Suppliers.Queries.GetProfile;
using baYan.Application.Featuers.Suppliers.Queries.GetSupplierbyId;
using baYan.Application.Featuers.Suppliers.Queries.GetTransactions;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(string? Name, int? InvoiceNo , int? Id)
        {
            var model = await _mediator.Send(new GetAllSuppliersQuery(Name, InvoiceNo , Id));
            return Ok(model);
        }

       
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AddSupplierDto supplier)
        {
            if (supplier.Id != 0)
            {
                var model = await _mediator.Send(new EditSupplierCommand(supplier));
                return Ok();

            }
            await _mediator.Send(new AddSupplierCommand(supplier));

            return Ok();

        }

        [HttpGet("GetbyId/{Id:int}")]
        public async Task<IActionResult> GetbyId(int Id)
        {
            var model = await _mediator.Send(new GetSupplierbyIdQuery(Id));
            return Ok(model);
        }

        [HttpGet("View/{Id:int}")]
        public async Task<IActionResult> ViewSupplier(int id)
        {
            var model = await _mediator.Send(new GetSupplierProfileQuery(id));

            return Ok(model);
        }

        [HttpGet("GetSuppliers")]
        public async Task<IActionResult> GetSuppliers(string value , CancellationToken cancellationToken)
        {
            var model = await _mediator.Send(new GetSupplierToJsonQuery(value , cancellationToken));

            return Ok(model);
        }

        [HttpGet("GetInvoices/{Id:int}")]
        public async Task<IActionResult> GetInvoices(int id)
        {
            var model = await _mediator.Send(new GetInvoicesQuery(id));
            return Ok(model);
        }

        [HttpGet("GetPayments/{Id:int}")]
        public async Task<IActionResult> GetPayments(int id)
        {
            var model = await _mediator.Send(new GetPaymentsQuery(id));
            return Ok(model);
        }

        [HttpGet("GetTransactions/{Id:int}")]
        public async Task<IActionResult> GetTransactions(int id)
        {
            var model = await _mediator.Send(new GetTransactionsQuery(id));
            return Ok(model);
        }

    }
}
