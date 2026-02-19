using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Models.Entities;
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
    public class InscricoesController : ControllerBase
    {
        private readonly IInscricoesService _inscricoesService;

        public InscricoesController(IInscricoesService inscricoesService)
        {
            _inscricoesService = inscricoesService;
        }

        // POST: /inscricoes-campeonato
        [HttpPost("inscricoes-campeonato")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] InscricaoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var entity = new InscricaoCampeonato
            {
                CampeonatoId = dto.CampeonatoId,
                TimeId = dto.TimeId,
                StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente
            };
            await _inscricoesService.CreateInscricaoAsync(entity);
            return Ok(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição criada com sucesso" });
        }

        // GET: /inscricoes-campeonato/{id}
        [HttpGet("inscricoes-campeonato/{id}")]
        [Authorize]
        public async Task<ActionResult<InscricaoDTO>> GetById(int id)
        {
            var inscricao = await _inscricoesService.GetInscricaoByIdAsync(id);
            if (inscricao == null)
                return NotFound(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição não encontrada" });
            var dto = new InscricaoDTO
            {
                Id = inscricao.Id,
                CampeonatoId = inscricao.CampeonatoId,
                TimeId = inscricao.TimeId ?? 0,
                Status = inscricao.StatusInscricao.ToString()
            };
            return Ok(dto);
        }

        // GET: /inscricoes-campeonato/campeonato/{campeonatoId}
        [HttpGet("inscricoes-campeonato/campeonato/{campeonatoId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<InscricaoDTO>>> GetByCampeonato(int campeonatoId)
        {
            var inscricoes = await _inscricoesService.GetInscricoesByCampeonatoIdAsync(campeonatoId);
            var dtos = inscricoes.Select(i => new InscricaoDTO
            {
                Id = i.Id,
                CampeonatoId = i.CampeonatoId,
                TimeId = i.TimeId ?? 0,
                Status = i.StatusInscricao.ToString()
            });
            return Ok(dtos);
        }

        // GET: /inscricoes-time/{timeId}
        [HttpGet("inscricoes-time/{timeId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<InscricaoDTO>>> GetByTime(int timeId)
        {
            var inscricoes = await _inscricoesService.GetInscricoesByTimeIdAsync(timeId);
            var dtos = inscricoes.Select(i => new InscricaoDTO
            {
                Id = i.Id,
                CampeonatoId = i.CampeonatoId,
                TimeId = i.TimeId ?? 0,
                Status = i.StatusInscricao.ToString()
            });
            return Ok(dtos);
        }

        // PUT: /inscricoes/{id}
        [HttpPut("inscricoes/{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] InscricaoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var exists = await _inscricoesService.GetInscricaoByIdAsync(id);
            if (exists == null)
                return NotFound(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição não encontrada" });
            var entity = new InscricaoCampeonato
            {
                Id = id,
                CampeonatoId = dto.CampeonatoId,
                TimeId = dto.TimeId,
                StatusInscricao = Enum.TryParse<FEMEE_BACKEND.Models.Enums.StatusInscricao>(dto.Status, out var status) ? status : FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente
            };
            await _inscricoesService.UpdateInscricaoAsync(id, entity);
            return Ok(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição atualizada com sucesso" });
        }

        // DELETE: /inscricoes/{id}
        [HttpDelete("inscricoes/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _inscricoesService.GetInscricaoByIdAsync(id);
            if (exists == null)
                return NotFound(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição não encontrada" });
            await _inscricoesService.DeleteInscricaoAsync(id);
            return Ok(new FEMEE_BACKEND.Controllers.DTOs.MessageDTO { Message = "Inscrição excluída com sucesso" });
        }
    }
}
