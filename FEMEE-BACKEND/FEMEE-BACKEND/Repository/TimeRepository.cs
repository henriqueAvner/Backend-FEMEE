using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Interfaces;

namespace FEMEE_BACKEND.Repository
{
    public class TimeRepository : GenericRepository<Time>, ITimeRepository
    {
        private readonly FemeeContext _context;
            
        public TimeRepository(FemeeContext context) : base(context)
        {
            _context = context;
        }

        public Task AtualizarDerrotasAsync(int timeId, int pontos = -3)
        {
            var result = _context.Times.Where(t => t.Id == timeId).FirstOrDefault();
            if (result != null)
            {
                result.Pontos += pontos;
                return Task.CompletedTask;
            }
            throw new Exception("Time não encontrado");

        }

        public Task AtualizarEmpatesAsync(int timeId, int pontos = +1)
        {
            var result = _context.Times.Where(t => t.Id == timeId).FirstOrDefault();
            if (result != null)
            {
                result.Pontos += pontos;
                return Task.CompletedTask;
            }
            throw new Exception("Time não encontrado");
        }

        public Task AtualizarVitoriasAsync(int timeId, int pontos = 3)
        {
            var result = _context.Times.Where(t => t.Id == timeId).FirstOrDefault();
            if (result != null)
            {
                result.Pontos += pontos;
                return Task.CompletedTask;
            }
            throw new Exception("Time não encontrado");
        }

        public Task<Time> GetBySlugAsync(string slug)
        {
            var result = _context.Times.Where(t => t.Slug == slug).FirstOrDefault();
            if (result != null)
            {
                return Task.FromResult(result);
            }
            throw new Exception("Time não encontrado");
        }

        public Task<IEnumerable<Time>> GetRankingAsync(int top = 10)
        {
            var resultList = _context.Times.OrderByDescending(t => t.Pontos).ThenByDescending(t => t.Vitorias).Take(top).ToList();
            return Task.FromResult((IEnumerable<Time>)resultList);
        }

        public Task<IEnumerable<Time>> GetTimesByCampeonatoIdAsync(int campeonatoId)
        {
            var result = _context.Times
                .Where(t => t.InscricoesCampeonatos.Any(ic => ic.CampeonatoId == campeonatoId))
                .ToList();

            return Task.FromResult((IEnumerable<Time>)result);
        }

        public Task<IEnumerable<Time>> GetTimesWithPlayersAsync()
        {
            var result = _context.Times
                .Where(t => t.Jogadores.Any(j => j != null))
                .Select(t => new 
                {
                    NomeTime = t.Nome,
                    Jogadores = t.Jogadores.Select(j => new 
                    {
                        j.NickName,
                        j.DataEntradaTime
                    })
                })
                .ToList();
            return Task.FromResult((IEnumerable<Time>)result);
        }    
    }
}
