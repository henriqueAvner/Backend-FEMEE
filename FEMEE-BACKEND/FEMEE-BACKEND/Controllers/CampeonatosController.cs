using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CampeonatosController : ControllerBase
    {
        private readonly ICampeonatoService _campeonatoService;

        public CampeonatosController(ICampeonatoService campeonatoService)
        {
            _campeonatoService = campeonatoService;
        }

        // GET: /campeonatos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CampeonatoDTO>>> GetAll()
        {
            var campeonatos = await _campeonatoService.GetAllAsync();
            var result = campeonatos.Select(c => new CampeonatoDTO
            {
                Id = c.Id,
                Name = c.Titulo!,
                Status = c.Status.ToString()
            });
            return Ok(result);
        }

        // GET: /campeonatos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CampeonatoDTO>> GetById(int id)
        {
            var campeonato = await _campeonatoService.GetByIdAsync(id);
            if (campeonato == null)
                return NotFound(new MessageDTO { Message = "Campeonato não encontrado" });
            return Ok(new CampeonatoDTO
            {
                Id = campeonato.Id,
                Name = campeonato.Titulo!,
                Status = campeonato.Status.ToString()
            });
        }

        // GET: /campeonatos/status/{status}
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<CampeonatoDTO>>> GetByStatus(StatusCampeonato status)
        {
            var campeonatos = await _campeonatoService.GetByStatusAsync(status);
            var result = campeonatos.Select(c => new CampeonatoDTO
            {
                Id = c.Id,
                Name = c.Titulo!,
                Status = c.Status.ToString()
            });
            return Ok(result);
        }

        // GET: /campeonatos/ativos
        [HttpGet("ativos")]
        public async Task<ActionResult<IEnumerable<CampeonatoDTO>>> GetAtivos()
        {
            var campeonatos = await _campeonatoService.GetCampeonatosAtivosAsync();
            var result = campeonatos.Select(c => new CampeonatoDTO
            {
                Id = c.Id,
                Name = c.Titulo!,
                Status = c.Status.ToString()
            });
            return Ok(result);
        }

        // POST: /campeonatos
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] CampeonatoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var campeonato = new Campeonato
            {
                Titulo = dto.Name,
                Status = FEMEE_BACKEND.Models.Enums.StatusCampeonato.InProgress // ou outro valor default
            };
            await _campeonatoService.AddAsync(campeonato);
            return Ok(new MessageDTO { Message = "Campeonato criado com sucesso" });
        }

        // PUT: /campeonatos/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] CampeonatoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var exists = await _campeonatoService.GetByIdAsync(id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Campeonato não encontrado" });
            exists.Titulo = dto.Name;
            exists.Status = FEMEE_BACKEND.Models.Enums.StatusCampeonato.Closed; // ou mapear do dto
            await _campeonatoService.UpdateAsync(exists);
            return Ok(new MessageDTO { Message = "Campeonato atualizado com sucesso" });
        }

        // DELETE: /campeonatos/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _campeonatoService.GetByIdAsync(id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Campeonato não encontrado" });
            await _campeonatoService.RemoveAsync(id);
            return Ok(new MessageDTO { Message = "Campeonato excluído com sucesso" });
        }
    }
}
