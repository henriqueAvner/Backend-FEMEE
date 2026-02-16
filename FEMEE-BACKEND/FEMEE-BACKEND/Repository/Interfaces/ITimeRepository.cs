using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Repository.Interfaces
{

    public interface ITimeRepository : IGenericRepository<Time>
    {
        Task<Time> GetBySlugAsync(string slug);
        Task<IEnumerable<Time>> GetRankingAsync(int top);
        Task<IEnumerable<Time>> GetTimesWithPlayersAsync();

        Task<IEnumerable<Time>> GetTimesByCampeonatoIdAsync(int campeonatoId);

    }
}
