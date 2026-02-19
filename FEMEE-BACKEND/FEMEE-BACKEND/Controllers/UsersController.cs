using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /users/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new MessageDTO { Message = "Usuário não encontrado" });
            var dto = new UserDTO
            {
                Id = user.Id,
                Name = user.Nome,
                Email = user.Email,
                TipoUsuario = user.TipoUsuario.ToString()
            };
            return Ok(dto);
        }

        // PUT: /users/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new MessageDTO { Message = "Usuário não encontrado" });
            user.Nome = dto.Name;
            user.Email = dto.Email;
            await _userService.UpdateUserAsync(user);
            return Ok(new MessageDTO { Message = "Usuário atualizado com sucesso" });
        }
    }
}
