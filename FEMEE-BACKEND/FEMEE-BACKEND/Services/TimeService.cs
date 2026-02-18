using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FEMEE_BACKEND.Services
{
    public class TimeService : ITimeService
    {
        private readonly ITimeRepository _timeRepository;

        public TimeService(ITimeRepository timeRepository)
        {
            _timeRepository = timeRepository;
        }

        public Task AtualizarDerrotasAsync(int timeId, int pontos = -3)
        {
            try
            {
                var time = _timeRepository.GetByIdAsync(timeId).Result;
                if (time == null)
                    throw new Exception("Time não encontrado.");
                time.Pontos += pontos;
                return _timeRepository.UpdateAsync(time);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao atualizar derrotas: {ex.Message}");
            }
        }



        public Task AtualizarEmpatesAsync(int timeId, int pontos = 1)
        {
            try
            {
                var time = _timeRepository.GetByIdAsync(timeId).Result;
                if (time == null)
                    throw new Exception("Time não encontrado.");
                time.Pontos += pontos;
                return _timeRepository.UpdateAsync(time);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao atualizar empates: {ex.Message}");
            }
        }



        public Task AtualizarVitoriasAsync(int timeId, int pontos = 3)
        {
            try
            {
                var time = _timeRepository.GetByIdAsync(timeId).Result;
                if (time == null)
                    throw new Exception("Time não encontrado.");
                time.Pontos += pontos;
                return _timeRepository.UpdateAsync(time);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao atualizar vitórias: {ex.Message}");
            }
        }

        public Task<Time> CreateTimeAsync(Time time)
        {
            try
            {
                // Validar campos obrigatórios
                if (string.IsNullOrWhiteSpace(time.Nome))
                    throw new Exception("Nome do time é obrigatório.");
                if (string.IsNullOrWhiteSpace(time.Slug))
                    throw new Exception("Slug do time é obrigatório.");

                // Não permitir nome ou slug duplicado
                var allTimes = _timeRepository.GetAllAsync().Result;
                if (allTimes.Any(t => t.Nome == time.Nome))
                    throw new Exception("Já existe um time com este nome.");
                if (allTimes.Any(t => t.Slug == time.Slug))
                    throw new Exception("Já existe um time com este slug.");

                time.CreatedAt = DateTime.UtcNow;
                time.UpdatedAt = DateTime.UtcNow;
                return _timeRepository.AddAsync(time);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao criar time: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Time>> GetAllTimesAsync()
        {
            try
            {
                return _timeRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter times: {ex.Message}");
            }
        }

        public Task<Time> GetBySlugAsync(string slug)
        {
            try
            {
                return _timeRepository.GetBySlugAsync(slug);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter time por slug: {ex.Message}");
            }
        }

        public Task<IEnumerable<Time>> GetRankingAsync(int top = 10)
        {
            try
            {
                return _timeRepository.GetRankingAsync(top);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter ranking: {ex.Message}");
            }
        }

        public Task<Time?> GetTimeByIdAsync(int id)
        {
            try
            {
                var findTime = _timeRepository.GetByIdAsync(id).Result;
                if (findTime == null)
                    throw new Exception("Time não encontrado.");
                return Task.FromResult<Time?>(findTime);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter time por ID: {ex.Message}");
            }
        }

        public Task<IEnumerable<Time>> GetTimesByCampeonatoIdAsync(int campeonatoId)
        {
            try
            {
                return _timeRepository.GetTimesByCampeonatoIdAsync(campeonatoId);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter times por campeonato ID: {ex.Message}");
            }
        }

        public Task<IEnumerable<Time>> GetTimesWithPlayersAsync()
        {
            try
            {
                return _timeRepository.GetTimesWithPlayersAsync();
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao obter times com jogadores: {ex.Message}");
            }
        }

        public Task<Time> UpdateTimeAsync(Time time, int id)
        {
            try
            {
                var original = _timeRepository.GetByIdAsync(id).Result;
                if (original == null)
                    throw new Exception("Time não encontrado.");

                // Não permitir update para nome/slug já existentes
                var allTimes = _timeRepository.GetAllAsync().Result;
                if (allTimes.Any(t => t.Id != id && t.Nome == time.Nome))
                    throw new Exception("Já existe outro time com este nome.");
                if (allTimes.Any(t => t.Id != id && t.Slug == time.Slug))
                    throw new Exception("Já existe outro time com este slug.");

                // Atualizar apenas campos permitidos
                original.Nome = time.Nome;
                original.Slug = time.Slug;
                original.LogoUrl = time.LogoUrl;
                original.Descricao = time.Descricao;
                original.UpdatedAt = DateTime.UtcNow;
                return _timeRepository.UpdateAsync(original).ContinueWith(_ => original);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar time: {ex.Message}", ex);
            }
        }

        public async Task DeleteTimeAsync(int id, Time time)
        {
            try
            {
                var timeEntity = await _timeRepository.GetByIdAsync(id);
                if (timeEntity == null)
                    throw new Exception("Time não encontrado.");

                // Não permitir exclusão se houver jogadores ativos
                if (timeEntity.Jogadores != null && timeEntity.Jogadores.Any(j => j.Status == FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo))
                    throw new Exception("Não é permitido excluir times com jogadores ativos.");

                // Não permitir exclusão se houver inscrições em campeonatos
                if (timeEntity.InscricoesCampeonatos != null && timeEntity.InscricoesCampeonatos.Any())
                    throw new Exception("Não é permitido excluir times inscritos em campeonatos.");

                await _timeRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao deletar time: {ex.Message}", ex);
            }
        }
    }
}
