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
                var findTime = _timeRepository.GetAllAsync().Result.FirstOrDefault(t => t.Nome == time.Nome);
                if (findTime != null)
                    throw new Exception("Time já existe.");
                time.CreatedAt = DateTime.UtcNow;
                time.UpdatedAt = DateTime.UtcNow;
                return _timeRepository.AddAsync(time);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao criar time: {ex.Message}");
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
            throw new NotImplementedException();
        }

        public async void DeleteTimeAsync(int id, Time time)
        {
            try
            {
                var timeEntity = await _timeRepository.GetByIdAsync(id);
                if (timeEntity == null)
                    throw new Exception("Time não encontrado.");
                await _timeRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                // Logar o erro
                throw new Exception($"Erro ao deletar time: {ex.Message}");
            }
        }
    }
}
