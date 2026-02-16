using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class RankingService : IRankingService
    {
        private readonly ITimeService _timeService;
        public RankingService(ITimeService timeService)
        {
            _timeService = timeService;
        }

        public Task<IEnumerable<Time>> GetRankingGeralAsync()
        {
            try
            {
                var ranking = _timeService.GetAllTimesAsync().Result
                    .OrderByDescending(t => t.Pontos)
                    .ThenByDescending(t => t.Vitorias)
                    .ToList();
                for (int i = 0; i < ranking.Count; i++)
                {
                    ranking[i].PosicaoRanking = i + 1;
                }
                return Task.FromResult(ranking.AsEnumerable());
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter o ranking geral.", ex);
            }
            
        }

        public Task<IEnumerable<Time>> GetRankingCampeonatoAsync(int campeonatoId)
        {
            try
            {
                var ranking = _timeService.GetTimesByCampeonatoIdAsync(campeonatoId).Result
                    .OrderByDescending(t => t.Pontos)
                    .ThenByDescending(t => t.Vitorias)
                    .ToList();
                for (int i = 0; i < ranking.Count; i++)
                {
                    ranking[i].PosicaoRanking = i + 1;
                }
                return Task.FromResult(ranking.AsEnumerable());
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter o ranking geral.", ex);
            }
        }
    }
}
