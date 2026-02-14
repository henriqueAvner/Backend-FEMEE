using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Interfaces;

namespace FEMEE_BACKEND.Repository
{
    public class CampeonatoRepository : GenericRepository<Campeonato>, ICampeonatoRepository
    {
        private readonly FemeeContext _context;
        public CampeonatoRepository(FemeeContext context) : base(context)
        {
            _context = context;
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosAtivosAsync()
        {
            var result = _context.Campeonatos.Where(c => c.Status == StatusCampeonato.Open).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosByJogoAsync(int jogoId)
        {
            var result = _context.Campeonatos.Where(c => c.JogoId == jogoId).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosComPartidasAsync()
        {
            var result = _context.Campeonatos.Where(c => c.Partidas.Any()).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<IEnumerable<Campeonato>> GetCampeonatosComTimesAsync()
        {
            var result = _context.Campeonatos.Where(c => c.NumeroInscritos > 0).ToList();
            return Task.FromResult(result.AsEnumerable());
        }

        public async Task<bool> IsTimeInscritoAsync(int campeonatoId, int timeId)
        {
            // Busca o time pelo ID
            var findTime = await _context.Times.FindAsync(timeId);
            // Busca o campeonato pelo ID
            var findCampeonato = await _context.Campeonatos.FindAsync(campeonatoId);

            // Verifica se o time ou o campeonato não foram encontrados
            if (findCampeonato == null || findTime == null)
            {
                return false; // Retorna falso se o campeonato ou time não existir
            }

            // Verifica se o time está inscrito no campeonato
            var isInscrito = findTime.InscricoesCampeonatos.Any(c => c.Id == campeonatoId);
            return isInscrito; // Retorna o resultado da verificação
        }
    }
}
