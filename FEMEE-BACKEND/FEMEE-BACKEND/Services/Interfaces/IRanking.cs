using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface IRanking
    {
        //obtem o ranking geral do campeonato
        Task<IEnumerable<Time>> GetRankingGeralAsync(int campeonatoId);

        //obtem o ranking de um campetonato especifico:
        Task<IEnumerable<Time>> GetRankingCampeonatoAsync(int campeonatoId);
    }
}
