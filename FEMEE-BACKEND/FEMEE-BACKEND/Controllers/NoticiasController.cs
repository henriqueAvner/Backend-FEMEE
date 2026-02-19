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
    public class NoticiasController : ControllerBase
    {
        private readonly INoticiasService _noticiasService;

        public NoticiasController(INoticiasService noticiasService)
        {
            _noticiasService = noticiasService;
        }

        // GET: /noticias?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<NoticiaPagedDTO>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var all = await _noticiasService.GetNoticiasAsync();
            var total = all.Count();
            var data = all.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(n => new NoticiaDTO
                {
                    Id = n.Id,
                    Title = n.Titulo ?? string.Empty,
                    Content = n.Conteudo ?? string.Empty,
                    Slug = n.Slug ?? string.Empty
                }).ToList();
            var result = new NoticiaPagedDTO
            {
                Data = data,
                Total = total
            };
            return Ok(result);
        }

        // GET: /noticias/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<NoticiaDTO>> GetById(int id)
        {
            var noticia = await _noticiasService.GetNoticiaByIdAsync(id);
            if (noticia == null)
                return NotFound(new MessageDTO { Message = "Notícia não encontrada" });
            return Ok(new NoticiaDTO
            {
                Id = noticia.Id,
                Title = noticia.Titulo ?? string.Empty,
                Content = noticia.Conteudo ?? string.Empty,
                Slug = noticia.Slug ?? string.Empty
            });
        }

        // GET: /noticias/slug/{slug}
        [HttpGet("slug/{slug}")]
        public async Task<ActionResult<NoticiaDTO>> GetBySlug(string slug)
        {
            var noticia = await _noticiasService.GetNoticiaBySlugAsync(slug);
            if (noticia == null)
                return NotFound(new MessageDTO { Message = "Notícia não encontrada" });
            return Ok(new NoticiaDTO
            {
                Id = noticia.Id,
                Title = noticia.Titulo ?? string.Empty,
                Content = noticia.Conteudo ?? string.Empty,
                Slug = noticia.Slug ?? string.Empty
            });
        }

        // POST: /noticias
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] NoticiaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var noticia = new Noticia
            {
                Titulo = dto.Title,
                Conteudo = dto.Content,
                Slug = dto.Slug
            };
            await _noticiasService.CreateNoticiaAsync(noticia);
            return Ok(new MessageDTO { Message = "Notícia criada com sucesso" });
        }

        // PUT: /noticias/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update([FromBody] NoticiaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var exists = await _noticiasService.GetNoticiaByIdAsync(dto.Id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Notícia não encontrada" });
            exists.Titulo = dto.Title;
            exists.Conteudo = dto.Content;
            exists.Slug = dto.Slug;
            await _noticiasService.UpdateNoticiaAsync(exists);
            return Ok(new MessageDTO { Message = "Notícia atualizada com sucesso" });
        }

        // DELETE: /noticias/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _noticiasService.GetNoticiaByIdAsync(id);
            if (exists == null)
                return NotFound(new MessageDTO { Message = "Notícia não encontrada" });
            await _noticiasService.DeleteNoticiaAsync(id);
            return Ok(new MessageDTO { Message = "Notícia excluída com sucesso" });
        }
    }
}
