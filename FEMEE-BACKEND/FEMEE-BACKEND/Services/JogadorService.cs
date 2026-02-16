using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class JogadorService : IJogadorService
    {
        private readonly IJogadorRepository _jogadorRepository;

        public JogadorService(IJogadorRepository jogadorRepository)
        {
            _jogadorRepository = jogadorRepository;
        }

        public Task<Jogador> CreateJogadorAsync(Jogador jogador)
        {
            try
            {
                var existingJogador = _jogadorRepository.GetByNickNameAsync(jogador.NickName).Result;
                if (existingJogador != null)
                {
                    throw new Exception("Já existe um jogador com esse NickName");
                }
               
                return _jogadorRepository.AddAsync(jogador);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao criar jogador", ex);
            }
        }

        public Task<bool> DeleteJogadorAsync(int id)
        {
            try
            {
                var existingJogador = _jogadorRepository.GetPlayerAsync(id).Result;
                if (existingJogador == null)
                {
                    throw new Exception("Jogador não encontrado");
                }
                _jogadorRepository.DeleteAsync(id).Wait();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao deletar jogador", ex);
            }
        }

        public Task<IEnumerable<Jogador>> GetAllJogadoresAsync()
        {
            try
            {
                return _jogadorRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogadores", ex);
            }
        }

        public Task<IEnumerable<Jogador>> GetByFuncaoAsync(FuncaoJogador funcao)
        {
            try
            {
                return _jogadorRepository.GetByFuncaoAsync(funcao);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogadores por função", ex);
            }
        }

        public Task<Jogador> GetByNickNameAsync(string nickName)
        {
            try
            {
                return _jogadorRepository.GetByNickNameAsync(nickName);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogador por NickName", ex);
            }
        }

        public Task<Jogador> GetJogadorByIdAsync(int id)
        {
            try
            {
                return _jogadorRepository.GetPlayerAsync(id);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogador por ID", ex);
            }
        }

        public Task<IEnumerable<Jogador>> GetJogadoresAtivosAsync(int timeId)
        {
            try
            {
                return _jogadorRepository.GetJogadoresAtivosAsync(timeId);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogadores ativos", ex);
            }
        }

        public Task<IEnumerable<Jogador>> GetJogadoresByTimeIdAsync(int timeId)
        {
            try
            {
                return _jogadorRepository.GetJogadoresByTimeIdAsync(timeId);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao obter jogadores por ID do time", ex);
            }
        }

        public async Task<Jogador> UpdateJogadorAsync(Jogador jogador)
        {
            try
            {
                var existingJogador = await _jogadorRepository.GetPlayerAsync(jogador.Id);
                if (existingJogador == null)
                {
                    throw new Exception("Jogador não encontrado");
                }
                await _jogadorRepository.UpdateAsync(jogador);
                return jogador;
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("Erro ao atualizar jogador", ex);
            }
        }
    }
}
