using baYan.Api.Dto;
using baYan.Data.Data;
using baYan.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace baYan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayMethodController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [HttpGet("GetAll")]
        public async Task<IActionResult> Index()
        {
           var model =  await _context.PaymentMethods.Where(e => !e.IsSystem).ToListAsync();

            return Ok(model);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult>GetById(int Id)
        {
            var model = await _context.PaymentMethods.Where(e => e.Id == Id).Select(p=> new PayMethodDto
            {
                Id = p.Id,
                IsActive = p.IsActive,
                Name = p.Name,
            })
                .FirstOrDefaultAsync();
            return Ok(model);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Add([FromBody]PayMethodDto method)
        {
            if (method.Id != 0)
            {
                var model = await _context.PaymentMethods.Where(e => e.Id == method.Id).FirstOrDefaultAsync();
                if(model != null)
                {
                    model.Name = method.Name;
                    model.IsActive = method.IsActive;
                    await _context.SaveChangesAsync();
                    return Ok();
                }
            }
            await _context.PaymentMethods.AddAsync(new PaymentMethod
            {
                IsActive = true,
                Name = method.Name,
                IsSystem = false,
            });
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("UpdateState")]
        public async Task<IActionResult> UpDateState(int id)
        {
            var method = await _context.PaymentMethods.FirstOrDefaultAsync(e => e.Id == id);

            if (method != null)
            {
                if (method.IsActive)
                {
                    method.IsActive = false;
                }
                else
                 method.IsActive = true;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("LookUp")]
        public async Task<IActionResult>GetLookUp()
        {
            var model =  await _context.PaymentMethods.Where(e=> e.IsActive == true)
                                                       .Select(p=> new { p.Id, p.Name,}).ToListAsync();
            return Ok(model);
        }
    }
}
