using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface IInscricoesService
    {
        Task<IEnumerable<InscricaoCampeonato>> GetInscricoesAsync();
        Task<InscricaoCampeonato> GetInscricaoByIdAsync(int id);
        Task<InscricaoCampeonato> CreateInscricaoAsync(InscricaoCampeonato inscricao);
        Task<InscricaoCampeonato> UpdateInscricaoAsync(int id, InscricaoCampeonato inscricao);
        Task<bool> DeleteInscricaoAsync(int id);
        Task<IEnumerable<InscricaoCampeonato>> GetInscricoesByCampeonatoIdAsync(int campeonatoId);
        Task<IEnumerable<InscricaoCampeonato>> GetInscricoesByTimeIdAsync(int timeId);

    }
}
