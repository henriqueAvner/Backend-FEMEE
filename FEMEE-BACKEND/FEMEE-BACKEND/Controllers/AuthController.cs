using Microsoft.AspNetCore.Mvc;
using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Services.Interfaces;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        // POST: auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = await _authService.AuthenticateAsync(request.Email, request.Password);
            if (token == null)
                return Unauthorized(new MessageDTO { Message = "Credenciais inválidas" });

            var user = await _userService.GetUserByEmailAsync(request.Email);
            if (user == null)
                return Unauthorized(new MessageDTO { Message = "Usuário não encontrado" });

            var userDto = new UserDTO
            {
                Id = user.Id,
                Name = user.Nome!,
                Email = user.Email!,
                TipoUsuario = user.TipoUsuario.ToString()
            };
            var response = new AuthLoginResponseDTO { Token = token, User = userDto };
            return Ok(response);
        }

        // POST: auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _userService.EmailExistsAsync(request.Email))
                return BadRequest(new MessageDTO { Message = "Email já cadastrado" });

            var user = new User
            {
                Nome = request.Name,
                Email = request.Email,
                TipoUsuario = FEMEE_BACKEND.Models.Enums.TipoUsuario.Usuario,
                Telefone = "",
            };
            await _authService.RegisterAsync(user, request.Password);
            return Ok(new MessageDTO { Message = "Usuário registrado com sucesso" });
        }
    }
}
