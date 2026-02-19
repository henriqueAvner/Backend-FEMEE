using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Controllers
{
    [ApiController]
    [Route("")]
    public class RankingController : ControllerBase
    {
        private readonly IRankingService _rankingService;

        public RankingController(IRankingService rankingService)
        {
            _rankingService = rankingService;
        }

        // GET: /ranking
        [HttpGet("ranking")]
        [Authorize]
        public async Task<IActionResult> GetRanking()
        {
            var times = await _rankingService.GetRankingGeralAsync();
            var result = times.Select(t => new FEMEE_BACKEND.Controllers.DTOs.RankingDTO
            {
                TeamName = t.Nome,
                Score = t.Pontos
            });
            return Ok(result);
        }

        // GET: /ranking/campeonato/{campeonatoId}
        [HttpGet("ranking/campeonato/{campeonatoId}")]
        [Authorize]
        public async Task<IActionResult> GetRankingByCampeonato(int campeonatoId)
        {
            var times = await _rankingService.GetRankingCampeonatoAsync(campeonatoId);
            var result = times.Select(t => new FEMEE_BACKEND.Controllers.DTOs.RankingDTO
            {
                TeamName = t.Nome,
                Score = t.Pontos
            });
            return Ok(result);
        }
    }
}
