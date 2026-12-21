using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Interfaces;
using Application.Common.Exceptions;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController:ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentService;
        public UserController(IMediator mediator,  ICurrentUserService currentService)
        {
            _mediator = mediator;
            _currentService=currentService;
        }
        [HttpPost("registro")]
        public async Task<IActionResult> Register([FromBody] CreateUserCommand command)
        {
            var uid = await _mediator.Send(command);
            return Ok(new { Message = "Usuario Registrado Correctamente", Uid = uid });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.EmailConfirmed) return StatusCode(StatusCodes.Status403Forbidden, result);
            return Ok(result);
               
        }

        [Authorize]
        [HttpGet("meToken")]
        public IActionResult GetTokenJWT()
        {
            return Ok(new
            {
                id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                username = User.FindFirst(ClaimTypes.Name)?.Value,
                rol = User.FindFirst(ClaimTypes.Role)?.Value
            });
        }
        [Authorize]
          [HttpGet("me")]
        public async Task<IActionResult?> GetUserByUid()
        {
            var uid = _currentService.Uid;
            if (uid== null) return Unauthorized();

            var usuario = await _mediator.Send(new GetUserByUidQuery(uid.Value));
            return Ok(usuario);
        }
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var usuarios = await _mediator.Send(new GetAllUsersQuery());
            return Ok(usuarios);
        }
        [HttpGet("id")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var usuarios = await _mediator.Send(new GetUserByIdQuery(id));
            return Ok(usuarios);
        }
    }
}
