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
                var findAlreadyExists = _campeonatoRepository.FindAsync(c => c.Titulo == campeonato.Titulo).Result.FirstOrDefault();
                if (findAlreadyExists != null)
                    throw new Exception("Campeonato já existe.");
                return _campeonatoRepository.AddAsync(campeonato);
            }
            catch (Exception ex)
            {
 
                throw new Exception("Ocorreu um erro ao adicionar o campeonato.", ex);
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
                throw new Exception("Ocorreu um erro ao obter os campeonatos.", ex);
            }
        }

        public Task<Campeonato> GetByIdAsync(int id)
        {
            try
            {
                return _campeonatoRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao obter o campeonato.", ex);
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
                throw new Exception("Ocorreu um erro ao obter os campeonatos ativos.", ex);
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
                throw new Exception("Ocorreu um erro ao obter os campeonatos por jogo.", ex);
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
                throw new Exception("Ocorreu um erro ao obter os campeonatos com partidas.", ex);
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
                throw new Exception("Ocorreu um erro ao obter os campeonatos com times.", ex);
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
                throw new Exception("Ocorreu um erro ao verificar a inscrição do time no campeonato.", ex);
            }
        }

        public Task RemoveAsync(int id)
        {
            try
            {
                var findAlreadyExists = _campeonatoRepository.GetByIdAsync(id).Result;
                if (findAlreadyExists == null)
                    throw new Exception("Campeonato não encontrado.");
                return _campeonatoRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao remover o campeonato.", ex);
            }
        }

        public Task UpdateAsync(Campeonato campeonato)
        {
            try
            {
                return _campeonatoRepository.UpdateAsync(campeonato);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao atualizar o campeonato.", ex);
            }
        }
    }
}
