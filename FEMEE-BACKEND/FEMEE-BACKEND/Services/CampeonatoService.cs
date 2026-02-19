using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class CampeonatoService : ICampeonatoService
    {
        private readonly ICampeonatoRepository _campeonatoRepository;

        public CampeonatoService(ICampeonatoRepository campeonatoRepository)
        {
            _campeonatoRepository = campeonatoRepository;
        }

        public Task AddAsync(Campeonato campeonato)
        {
            try
            {
                // Não permitir datas inválidas
                if (campeonato.DataInicio < DateTime.UtcNow)
                    throw new Exception("A data de início deve ser futura.");
                if (campeonato.DataFim <= campeonato.DataInicio)
                    throw new Exception("A data de fim deve ser após a data de início.");
                if (campeonato.DataLimiteInscricao > campeonato.DataInicio)
                    throw new Exception("A data limite de inscrição deve ser antes da data de início.");

                // Não permitir campeonatos duplicados pelo título
                var findAlreadyExists = _campeonatoRepository.FindAsync(c => c.Titulo == campeonato.Titulo).Result.FirstOrDefault();
                if (findAlreadyExists != null)
                    throw new Exception("Já existe um campeonato com este título.");

                // Não permitir número de vagas menor que 2
                if (campeonato.NumeroVagas < 2)
                    throw new Exception("O campeonato deve ter pelo menos 2 vagas.");

                campeonato.Status = StatusCampeonato.Open;
                campeonato.CreatedAt = DateTime.UtcNow;
                campeonato.UpdatedAt = DateTime.UtcNow;
                return _campeonatoRepository.AddAsync(campeonato);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao adicionar campeonato: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetAllAsync()
        {
            try
            {
                return _campeonatoRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos: {ex.Message}", ex);
            }
        }

        public Task<Campeonato> GetByIdAsync(int id)
        {
            try
            {
                var campeonato = _campeonatoRepository.GetByIdAsync(id).Result;
                if (campeonato == null)
                    throw new Exception("Campeonato não encontrado.");
                return Task.FromResult(campeonato);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonato: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetByStatusAsync(StatusCampeonato status)
        {
            try
            {
                return _campeonatoRepository.FindAsync(c => c.Status == status);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos por status {status}: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosAtivosAsync()
        {
            try
            {
                return _campeonatoRepository.FindAsync(c => c.Status == StatusCampeonato.Open || c.Status == StatusCampeonato.InProgress);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos ativos: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosByJogoAsync(int jogoId)
        {
            try
            {
                return _campeonatoRepository.GetCampeonatosByJogoAsync(jogoId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos por jogo: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosComPartidasAsync()
        {
            try
            {
                return _campeonatoRepository.GetCampeonatosComPartidasAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos com partidas: {ex.Message}", ex);
            }
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosComTimesAsync()
        {
            try
            {
                return _campeonatoRepository.GetCampeonatosComTimesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter campeonatos com times: {ex.Message}", ex);
            }
        }

        public Task<bool> IsTimeInscritoAsync(int campeonatoId, int timeId)
        {
            try
            {
                return _campeonatoRepository.IsTimeInscritoAsync(campeonatoId, timeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao verificar inscrição do time: {ex.Message}", ex);
            }
        }

        public Task RemoveAsync(int id)
        {
            try
            {
                var campeonato = _campeonatoRepository.GetByIdAsync(id).Result;
                if (campeonato == null)
                    throw new Exception("Campeonato não encontrado.");
                // Não permitir exclusão se já iniciado ou finalizado
                if (campeonato.Status == StatusCampeonato.InProgress || campeonato.Status == StatusCampeonato.Closed)
                    throw new Exception("Não é permitido excluir campeonatos em andamento ou finalizados.");
                return _campeonatoRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao remover campeonato: {ex.Message}", ex);
            }
        }

        public Task UpdateAsync(Campeonato campeonato)
        {
            try
            {
                var original = _campeonatoRepository.GetByIdAsync(campeonato.Id).Result;
                if (original == null)
                    throw new Exception("Campeonato não encontrado.");
                // Não permitir edição se já finalizado
                if (original.Status == StatusCampeonato.Closed)
                    throw new Exception("Não é permitido editar campeonatos finalizados.");
                // Não permitir alteração de datas para o passado
                if (campeonato.DataInicio < DateTime.UtcNow)
                    throw new Exception("A data de início deve ser futura.");
                if (campeonato.DataFim <= campeonato.DataInicio)
                    throw new Exception("A data de fim deve ser após a data de início.");
                if (campeonato.DataLimiteInscricao > campeonato.DataInicio)
                    throw new Exception("A data limite de inscrição deve ser antes da data de início.");
                // Não permitir redução de vagas abaixo do número de inscritos
                if (campeonato.NumeroVagas < original.NumeroInscritos)
                    throw new Exception("O número de vagas não pode ser menor que o número de inscritos.");
                campeonato.UpdatedAt = DateTime.UtcNow;
                return _campeonatoRepository.UpdateAsync(campeonato);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar campeonato: {ex.Message}", ex);
            }
        }
    }
}
