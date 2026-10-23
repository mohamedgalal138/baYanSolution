using baYan.Application.Featuers.ExpensesCategory.Commands.AddExpenseCategory;
using baYan.Application.Featuers.ExpensesCategory.Commands.EditExpenseCategory;
using baYan.Application.Featuers.ExpensesCategory.DTO;
using baYan.Application.Featuers.ExpensesCategory.Queries.GetAll;
using baYan.Application.Featuers.ExpensesCategory.Queries.GetById;
using baYan.Application.Featuers.ExpensesCategory.Queries.Lookup;
using baYan.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesCategoriesController(IMediator mediator) : ControllerBase
    {

        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index()
        {
            var Model = await _mediator.Send(new GetAllExpenseCategoryQuery());
            return Ok(Model);
        }


        [HttpGet("GetbyId/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _mediator.Send(new GetExpenseCategoryQuery(id));
            return Ok(model);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody]AddExCategoryDto model)
        {
            if (model.Id != 0)
            {
                await _mediator.Send(new EditExpenseCategoryCommand(model));
            }
            else
            {
                await _mediator.Send(new AddExpenseCategoryCommand(model));

            }

            return Ok();

        }

        [HttpGet("LookUp")]
        public async Task<IActionResult> LookUp()
        {
            var model = await _mediator.Send(new ExCategoryLookUpQuery());
            return Ok(model);
        }
    }
}
