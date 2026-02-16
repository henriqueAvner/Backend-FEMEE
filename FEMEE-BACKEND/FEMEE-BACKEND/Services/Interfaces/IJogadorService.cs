using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface IJogadorService
    {
        Task<IEnumerable<Jogador>> GetAllJogadoresAsync();
        Task<Jogador> GetJogadorByIdAsync(int id);
        Task<Jogador> CreateJogadorAsync(Jogador jogador);
        Task<Jogador> UpdateJogadorAsync(Jogador jogador);
        Task<bool> DeleteJogadorAsync(int id);
        Task<IEnumerable<Jogador>> GetJogadoresByTimeIdAsync(int timeId);
        Task<IEnumerable<Jogador>> GetJogadoresAtivosAsync(int timeId);

        Task<Jogador> GetByNickNameAsync(string nickName);

        Task<IEnumerable<Jogador>> GetByFuncaoAsync(FuncaoJogador funcao);


    }
}
