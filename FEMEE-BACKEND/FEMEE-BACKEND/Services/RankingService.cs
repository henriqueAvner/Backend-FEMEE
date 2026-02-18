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
                var times = _timeService.GetAllTimesAsync().Result;
                if (times == null || !times.Any())
                    throw new Exception("Nenhum time encontrado para ranking.");
                var ranking = times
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
                throw new Exception($"Erro ao obter ranking geral: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Time>> GetRankingCampeonatoAsync(int campeonatoId)
        {
            try
            {
                var times = _timeService.GetTimesByCampeonatoIdAsync(campeonatoId).Result;
                if (times == null || !times.Any())
                    throw new Exception("Nenhum time encontrado para este campeonato.");
                var ranking = times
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
                throw new Exception($"Erro ao obter ranking do campeonato: {ex.Message}", ex);
            }
        }
    }
}
