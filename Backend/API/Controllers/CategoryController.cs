using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Categories.Commands;
using Application.Features.Categories.Queries;
namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddCategoryCommand command)
        {
            var nombre = await _mediator.Send(command);
            return Ok(new { Message = "Categoria registrada correctamente", Nombre = nombre });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetByIdCategoryQuery(id));
            return Ok(result);
        }
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { Message = $"Categoria {result} actualizado correctamente" });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result= await _mediator.Send(new DeleteCategoryCommand(id));
            return Ok(new { message = $"{result} Fue eliminado" });
        }
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var result=  await _mediator.Send(new GetAllCategoriesQuery());
            return Ok(result);
        }
    }
}