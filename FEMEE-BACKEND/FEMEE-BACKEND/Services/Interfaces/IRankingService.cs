using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface IRankingService
    {
        //obtem o ranking geral
        Task<IEnumerable<Time>> GetRankingGeralAsync();

        //obtem o ranking de um campetonato especifico:
        Task<IEnumerable<Time>> GetRankingCampeonatoAsync(int campeonatoId);
    }
}
