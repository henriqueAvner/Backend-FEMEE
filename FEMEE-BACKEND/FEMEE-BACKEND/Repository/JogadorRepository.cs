using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Interfaces;

namespace FEMEE_BACKEND.Repository
{
    public class JogadorRepository : GenericRepository<Jogador>, IJogadorRepository
    {
        private readonly FemeeContext _context;
            
        public JogadorRepository(FemeeContext context) : base(context)
        {
            _context = context;
        }

        public Task<IEnumerable<Jogador>> GetByFuncaoAsync(FuncaoJogador funcao)
        {
            var result = _context.Jogadores.Where(j => j.Funcao == funcao).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<Jogador> GetByNickNameAsync(string nickName)
        {
            var result = _context.Jogadores.FirstOrDefault(j => j.NickName == nickName);
            if (result != null)
            {
                return Task.FromResult(result);
            }
            throw new Exception("Jogador não encontrado");
        }

        public Task<IEnumerable<Jogador>> GetJogadoresAtivosAsync(int timeId)
        {
            var result = _context.Jogadores.Where(j => j.TimeId == timeId && j.Status == StatusJogador.Ativo).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<IEnumerable<Jogador>> GetJogadoresByTimeIdAsync(int timeId)
        {
            var result = _context.Jogadores.Where(j => j.TimeId == timeId).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<Jogador> GetPlayerAsync(int jogadorId)
        {
            var result = _context.Jogadores.FirstOrDefault(j => j.Id == jogadorId);
            if (result != null)
            {
                return Task.FromResult(result);
            }
            throw new Exception("Jogador não encontrado");
        }
    }
}
