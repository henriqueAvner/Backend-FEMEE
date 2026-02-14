using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Repository.Interfaces
{

    public interface ICampeonatoRepository : IGenericRepository<Campeonato>
    {
        Task<IEnumerable<Campeonato>> GetCampeonatosAtivosAsync();

        Task<IEnumerable<Campeonato>> GetCampeonatosComTimesAsync();

        Task<IEnumerable<Campeonato>> GetCampeonatosByJogoAsync(int jogoId);

        Task<IEnumerable<Campeonato>> GetCampeonatosComPartidasAsync();

        Task<bool> IsTimeInscritoAsync(int campeonatoId, int timeId);

    }
}
