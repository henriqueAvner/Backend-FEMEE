using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class InscricoesService : IInscricoesService
    {
        private readonly IInscricaoCampeonatoRepository _inscricoesRepository;
        public InscricoesService(IInscricaoCampeonatoRepository inscricoesRepository)
        {
            _inscricoesRepository = inscricoesRepository;
        }


        public Task<InscricaoCampeonato> CreateInscricaoAsync(InscricaoCampeonato inscricao)
        {
            try
            {
                var findInscricao = _inscricoesRepository.GetInscricaoByIdAsync(inscricao.TimeId ?? 0).Result;
                if (findInscricao != null)
                {
                    throw new Exception("Time já inscrito no campeonato.");
                }
                _inscricoesRepository.AddInscricaoAsync(inscricao);
                return Task.FromResult(inscricao);
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error creating inscrição: {ex.Message}");
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public Task<bool> DeleteInscricaoAsync(int id)
        {
            try
            {
                var findInscricao = _inscricoesRepository.GetInscricaoByIdAsync(id).Result;
                if (findInscricao == null)
                {
                    throw new Exception("Inscrição não encontrada.");
                }
                _inscricoesRepository.DeleteInscricaoAsync(id);
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error deleting inscrição: {ex.Message}");
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public Task<InscricaoCampeonato> GetInscricaoByIdAsync(int id)
        {
            try
            {
                var findInscricao = _inscricoesRepository.GetInscricaoByIdAsync(id).Result;
                if (findInscricao == null)
                {
                    throw new Exception("Inscrição não encontrada.");
                }
                return Task.FromResult(findInscricao);
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error retrieving inscrição: {ex.Message}");
                throw; // Rethrow the exception to be handled by the caller
            }
        }
        public Task<IEnumerable<InscricaoCampeonato>> GetInscricoesAsync()
        {
            try
            {
                var inscricoes = _inscricoesRepository.GetInscricoesAsync().Result;
                return Task.FromResult(inscricoes);
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error retrieving inscrições: {ex.Message}");
                throw; // Rethrow the exception to be handled by the caller
            }
        }

        public Task<IEnumerable<InscricaoCampeonato>> GetInscricoesByCampeonatoIdAsync(int campeonatoId)
        {
            try
            {
                // Não existe o método GetInscricoesByCampeonatoIdAsync no repositório.
                // Solução: buscar todas as inscrições e filtrar pelo campeonatoId.
                var inscricoes = _inscricoesRepository.GetInscricoesAsync().Result
                    .Where(i => i.CampeonatoId == campeonatoId);
                return Task.FromResult(inscricoes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving inscrições: {ex.Message}");
                throw;
            }
        }

        public Task<IEnumerable<InscricaoCampeonato>> GetInscricoesByTimeIdAsync(int timeId)
        {
            try
            {
                // Não existe o método GetInscricoesByTimeIdAsync no repositório.
                // Solução: buscar todas as inscrições e filtrar pelo timeId.
                var inscricoes = _inscricoesRepository.GetInscricoesAsync().Result
                    .Where(i => i.TimeId == timeId);
                return Task.FromResult(inscricoes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving inscrições: {ex.Message}");
                throw;
            }
        }

        public Task<InscricaoCampeonato> UpdateInscricaoAsync(int id, InscricaoCampeonato inscricao)
        {
            try
            {
                var findInscricao = _inscricoesRepository.GetInscricaoByIdAsync(id).Result;
                if (findInscricao == null)
                {
                    throw new Exception("Inscrição não encontrada.");
                }
                _inscricoesRepository.UpdateInscricaoAsync(findInscricao);
                return Task.FromResult(findInscricao);
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error updating inscrição: {ex.Message}");
                throw; // Rethrow the exception to be handled by the caller
            }
        }
    }
}
