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
                // Validar campos obrigatórios
                if (string.IsNullOrWhiteSpace(jogador.NickName))
                    throw new Exception("NickName é obrigatório.");
                if (jogador.UserId <= 0)
                    throw new Exception("UserId é obrigatório.");

                // Não permitir nick duplicado
                var existingJogador = _jogadorRepository.GetByNickNameAsync(jogador.NickName).Result;
                if (existingJogador != null)
                    throw new Exception("Já existe um jogador com esse NickName.");

                // Não permitir userId duplicado
                var allJogadores = _jogadorRepository.GetAllAsync().Result;
                if (allJogadores.Any(j => j.UserId == jogador.UserId))
                    throw new Exception("Já existe um jogador para este usuário.");

                // Status inicial
                jogador.Status = StatusJogador.Ativo;
                jogador.DataEntradaTime = DateTime.UtcNow;
                return _jogadorRepository.AddAsync(jogador);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao criar jogador: {ex.Message}", ex);
            }
        }

        public Task<bool> DeleteJogadorAsync(int id)
        {
            try
            {
                var existingJogador = _jogadorRepository.GetPlayerAsync(id).Result;
                if (existingJogador == null)
                    throw new Exception("Jogador não encontrado.");

                // Não permitir exclusão se está em time
                // if (existingJogador.TimeId != null)
                //     throw new Exception("Não é permitido excluir jogador vinculado a um time.");

                // Não permitir exclusão se status não for Inativo
                if (existingJogador.Status != StatusJogador.Inativo)
                    throw new Exception("Só é permitido excluir jogadores inativos.");

                _jogadorRepository.DeleteAsync(id).Wait();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao deletar jogador: {ex.Message}", ex);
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
                    throw new Exception("Jogador não encontrado.");

                // Não permitir alteração de função se está em time
                // if (existingJogador.TimeId != null && existingJogador.Funcao != jogador.Funcao)
                //     throw new Exception("Não é permitido alterar a função de um jogador vinculado a um time.");

                // Não permitir alteração de nickname para duplicado
                var allJogadores = await _jogadorRepository.GetAllAsync();
                if (allJogadores.Any(j => j.Id != jogador.Id && j.NickName == jogador.NickName))
                    throw new Exception("Já existe outro jogador com esse NickName.");

                await _jogadorRepository.UpdateAsync(jogador);
                return jogador;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar jogador: {ex.Message}", ex);
            }
        }
    }
}
