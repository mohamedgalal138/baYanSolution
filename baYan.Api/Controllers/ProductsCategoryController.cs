using baYan.Application.Featuers.ProductsCategory.Commands.Create;
using baYan.Application.Featuers.ProductsCategory.Commands.CreateSubCategory;
using baYan.Application.Featuers.ProductsCategory.Commands.Edit;
using baYan.Application.Featuers.ProductsCategory.Dto;
using baYan.Application.Featuers.ProductsCategory.Queries.GetAll;
using baYan.Application.Featuers.ProductsCategory.Queries.GetbyId;
using baYan.Application.Featuers.ProductsCategory.Queries.GetCategoryList;
using baYan.Application.Featuers.ProductsCategory.Queries.GetSubCategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsCategoryController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _mediator.Send(new GetAllCategoryQuery());
            return Ok(list);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody]AddProductCategoryDto dto)
        {
            if (dto.Id != 0)
            {
                var Result = await _mediator.Send(new EditProductCategoryCommand(dto));
                return Ok(Result);
            }

            var Resutl = await _mediator.Send(new CreateProductCategoryCommand(dto));
            return Ok(Resutl);
        }

        [HttpGet("GetbyId/{Id:int}")]
        public async Task<IActionResult> GetbyId(int Id)
        {
            var model = await _mediator.Send(new GetProductCategorybyIdQuery(Id));

            return Ok(model);
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategoryList()
        {
            var list = await _mediator.Send(new GetCategoryListQuery());
            return Ok(list);
        }

        [HttpGet("GetSubCategories/{CategoryId:int}")]
        public async Task<IActionResult> GetSubCategoryList( int CategoryId)
        {
            var SubList = await _mediator.Send(new GetSubCategoryListQuery(CategoryId));
            return Ok(SubList);
        }

        [HttpPost("CreateSubCategory")]
        public async Task<IActionResult> CreateSubCategory([FromBody] AddSubCategoryDto dto)
        {
            var Result = await _mediator.Send(new CreateSubCategoryCommand(dto));
            if (!Result) return BadRequest();

            return Ok(Result);
        }
    }
}
