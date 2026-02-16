using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Repository.Interfaces
{
    public interface IInscricaoCampeonatoRepository
    {
        Task<IEnumerable<InscricaoCampeonato>> GetInscricoesAsync();
        Task<InscricaoCampeonato> GetInscricaoByIdAsync(int id);
        Task AddInscricaoAsync(InscricaoCampeonato inscricao);
        Task UpdateInscricaoAsync(InscricaoCampeonato inscricao);
        Task DeleteInscricaoAsync(int id);
    }
}
