using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface ICampeonatoService
    {
        Task<IEnumerable<Campeonato>> GetAllAsync();
        Task<Campeonato> GetByIdAsync(int id);
        Task AddAsync(Campeonato campeonato);
        Task UpdateAsync(Campeonato campeonato);
        Task RemoveAsync(int id);

        Task<IEnumerable<Campeonato>> GetByStatusAsync(StatusCampeonato status);
        Task<IEnumerable<Campeonato>> GetCampeonatosAtivosAsync();
        Task<IEnumerable<Campeonato>> GetCampeonatosComTimesAsync();
        Task<IEnumerable<Campeonato>> GetCampeonatosByJogoAsync(int jogoId);
        Task<IEnumerable<Campeonato>> GetCampeonatosComPartidasAsync();
        Task<bool> IsTimeInscritoAsync(int campeonatoId, int timeId);

    }
}
