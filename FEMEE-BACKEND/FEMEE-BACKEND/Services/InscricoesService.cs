using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class InscricoesService : IInscricoesService
    {
        private readonly IInscricaoCampeonatoRepository _inscricoesRepository;
        private readonly ICampeonatoRepository _campeonatoRepository;
        public InscricoesService(IInscricaoCampeonatoRepository inscricoesRepository, ICampeonatoRepository campeonatoRepository)
        {
            _inscricoesRepository = inscricoesRepository;
            _campeonatoRepository = campeonatoRepository;
        }


        public Task<InscricaoCampeonato> CreateInscricaoAsync(InscricaoCampeonato inscricao)
        {
            try
            {
                // Validar campos obrigatórios
                if (inscricao.CampeonatoId <= 0 || inscricao.TimeId == null)
                    throw new Exception("CampeonatoId e TimeId são obrigatórios.");

                // Validar existência do campeonato
                var campeonato = _campeonatoRepository.GetByIdAsync(inscricao.CampeonatoId).Result;
                if (campeonato == null)
                    throw new Exception("Campeonato não encontrado.");

                // Verificar se o campeonato está aberto para inscrições
                if (campeonato.Status != FEMEE_BACKEND.Models.Enums.StatusCampeonato.Open)
                    throw new Exception("Inscrições não estão abertas para este campeonato.");
                if (DateTime.UtcNow > campeonato.DataLimiteInscricao)
                    throw new Exception("O prazo de inscrição para este campeonato já expirou.");

                // Verificar se o time já está inscrito
                var inscricoes = _inscricoesRepository.GetInscricoesAsync().Result;
                if (inscricoes.Any(i => i.CampeonatoId == inscricao.CampeonatoId && i.TimeId == inscricao.TimeId))
                    throw new Exception("Este time já está inscrito neste campeonato.");

                // Verificar limite de vagas
                int inscritos = inscricoes.Count(i => i.CampeonatoId == inscricao.CampeonatoId);
                if (inscritos >= campeonato.NumeroVagas)
                    throw new Exception("O limite de vagas para este campeonato foi atingido.");

                inscricao.DataInscricao = DateTime.UtcNow;
                inscricao.StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente;
                _inscricoesRepository.AddInscricaoAsync(inscricao);
                return Task.FromResult(inscricao);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao criar inscrição: {ex.Message}", ex);
            }
        }

        public Task<bool> DeleteInscricaoAsync(int id)
        {
            try
            {
                var findInscricao = _inscricoesRepository.GetInscricaoByIdAsync(id).Result;
                if (findInscricao == null)
                    throw new Exception("Inscrição não encontrada.");

                // Não permitir remoção de inscrições aprovadas
                if (findInscricao.StatusInscricao == FEMEE_BACKEND.Models.Enums.StatusInscricao.Aprovada)
                    throw new Exception("Não é permitido remover inscrições já aprovadas.");

                // Não permitir remoção se o campeonato já iniciou
                var campeonato = _campeonatoRepository.GetByIdAsync(findInscricao.CampeonatoId).Result;
                if (campeonato != null && campeonato.DataInicio <= DateTime.UtcNow)
                    throw new Exception("Não é permitido remover inscrições de campeonatos já iniciados.");

                _inscricoesRepository.DeleteInscricaoAsync(id);
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao remover inscrição: {ex.Message}", ex);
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
                    throw new Exception("Inscrição não encontrada.");

                // Não permitir edição de inscrições aprovadas
                if (findInscricao.StatusInscricao == FEMEE_BACKEND.Models.Enums.StatusInscricao.Aprovada)
                    throw new Exception("Não é permitido editar inscrições já aprovadas.");

                // Não permitir edição se o campeonato já iniciou
                var campeonato = _campeonatoRepository.GetByIdAsync(findInscricao.CampeonatoId).Result;
                if (campeonato != null && campeonato.DataInicio <= DateTime.UtcNow)
                    throw new Exception("Não é permitido editar inscrições de campeonatos já iniciados.");

                // Atualizar apenas campos permitidos
                findInscricao.StatusInscricao = inscricao.StatusInscricao;
                findInscricao.Observacoes = inscricao.Observacoes;
                _inscricoesRepository.UpdateInscricaoAsync(findInscricao);
                return Task.FromResult(findInscricao);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar inscrição: {ex.Message}", ex);
            }
        }
    }
}
