using baYan.Application.Featuers.JournalEntries.Commands.AddJournalEntry;
using baYan.Application.Featuers.JournalEntries.Commands.EditJournalEntry;
using baYan.Application.Featuers.JournalEntries.DTO;
using baYan.Application.Featuers.JournalEntries.Queries.GetAll;
using baYan.Application.Featuers.JournalEntries.Queries.GetJournalbyId;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalEntriesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index(int? entryId, DateTime? Date)
        {

            var model = await _mediator.Send(new GetAllEntryQuery(entryId, Date));
            return Ok(model);
        }


        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int Id)
        {
            var model = await _mediator.Send(new GetJournalByIdQuery(Id));

            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody]AddJournalEntryDTO model)
        {
            if (model.Id == 0)
            {
                var ModelId = await _mediator.Send(new AddJournalEntryCommand(model));
                return Ok();
            }


            var EditId = await _mediator.Send(new EditJournalEntryCommand(model));
            return Ok();
        }

        [HttpGet("ViewEntry/{id:int}")]
        public async Task<IActionResult> EntryView(int Id)
        {
            var model = await _mediator.Send(new GetJournalByIdQuery(Id));
            return Ok(model);
        }

    }
}
