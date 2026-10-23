using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRefundController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

    }
}
