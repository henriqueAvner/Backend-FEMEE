using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Repository.Interfaces
{

    public interface ITimeRepository : IGenericRepository<Time>
    {
        Task<Time> GetBySlugAsync(string slug);
        Task<IEnumerable<Time>> GetRankingAsync(int top = 10);
        Task<IEnumerable<Time>> GetTimesWithPlayersAsync();

        Task<IEnumerable<Time>> GetTimesByCampeonatoIdAsync(int campeonatoId);

        Task AtualizarVitoriasAsync(int timeId, int pontos = 3);
        Task AtualizarEmpatesAsync(int timeId, int pontos = 1);
        Task AtualizarDerrotasAsync(int timeId, int pontos = -3);


    }
}
