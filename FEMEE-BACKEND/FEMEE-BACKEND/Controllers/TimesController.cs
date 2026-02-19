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
    public class TimesController : ControllerBase
    {
        private readonly ITimeService _timeService;

        public TimesController(ITimeService timeService)
        {
            _timeService = timeService;
        }

        // GET: /times
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TimeDTO>>> GetAll()
        {
            var times = await _timeService.GetAllTimesAsync();
            var result = times.Select(t => new TimeDTO
            {
                Id = t.Id,
                Name = t.Nome ?? string.Empty,
                Slug = t.Slug ?? string.Empty
            });
            return Ok(result);
        }

        // GET: /times/paged?page=1&pageSize=10
        [HttpGet("paged")]
        public async Task<ActionResult<TimePagedDTO>> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var all = await _timeService.GetAllTimesAsync();
            var total = all.Count();
            var data = all.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(t => new TimeDTO
                {
                    Id = t.Id,
                    Name = t.Nome ?? string.Empty,
                    Slug = t.Slug ?? string.Empty
                }).ToList();
            var result = new TimePagedDTO
            {
                Data = data,
                Total = total
            };
            return Ok(result);
        }

        // GET: /times/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TimeDTO>> GetById(int id)
        {
            var time = await _timeService.GetTimeByIdAsync(id);
            if (time == null)
                return NotFound(new MessageDTO { Message = "Time não encontrado" });
            return Ok(new TimeDTO
            {
                Id = time.Id,
                Name = time.Nome ?? string.Empty,
                Slug = time.Slug ?? string.Empty
            });
        }

        // GET: /times/slug/{slug}
        [HttpGet("slug/{slug}")]
        public async Task<ActionResult<TimeDTO>> GetBySlug(string slug)
        {
            var time = await _timeService.GetBySlugAsync(slug);
            if (time == null)
                return NotFound(new MessageDTO { Message = "Time não encontrado" });
            return Ok(new TimeDTO
            {
                Id = time.Id,
                Name = time.Nome ?? string.Empty,
                Slug = time.Slug ?? string.Empty
            });
        }

        // POST: /times
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] TimeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var time = new Time
            {
                Nome = dto.Name,
                Slug = dto.Slug
            };
            await _timeService.CreateTimeAsync(time);
            return Ok(new MessageDTO { Message = "Time criado com sucesso" });
        }

        // PUT: /times/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] TimeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var exists = await _timeService.GetTimeByIdAsync(id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Time não encontrado" });
            exists.Nome = dto.Name;
            exists.Slug = dto.Slug;
            await _timeService.UpdateTimeAsync(exists, id);
            return Ok(new MessageDTO { Message = "Time atualizado com sucesso" });
        }

        // DELETE: /times/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _timeService.GetTimeByIdAsync(id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Time não encontrado" });
            await _timeService.DeleteTimeAsync(id);
            return Ok(new MessageDTO { Message = "Time excluído com sucesso" });
        }
    }
}
