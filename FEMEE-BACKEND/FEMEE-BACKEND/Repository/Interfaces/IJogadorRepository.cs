using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;

namespace FEMEE_BACKEND.Repository.Interfaces
{

    public interface IJogadorRepository : IGenericRepository<Jogador>
    {
        Task<IEnumerable<Jogador>> GetJogadoresByTimeIdAsync(int timeId);
        Task<IEnumerable<Jogador>> GetJogadoresAtivosAsync(int timeId);

        Task<Jogador> GetByNickNameAsync(string nickName);

        Task<IEnumerable<Jogador>> GetByFuncaoAsync(FuncaoJogador funcao);

        Task<Jogador> GetPlayerAsync(int jogadorId);

    }
    
}
