using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.Interfaces;

namespace FEMEE_BACKEND.Repository
{
    public class InscricaoCampeonatoRepository : IInscricaoCampeonatoRepository
    {
        private readonly FemeeContext _context;

        public InscricaoCampeonatoRepository(FemeeContext context)
        {
            _context = context;
        }

        public Task AddInscricaoAsync(InscricaoCampeonato inscricao)
        {
            _context.InscricoesCampeonato.Add(inscricao);
            _context.SaveChanges();
            return Task.CompletedTask;
        }

        public Task DeleteInscricaoAsync(int id)
        {
            var findInscricao = _context.InscricoesCampeonato.Find(id);
            if (findInscricao != null)
            {
                _context.InscricoesCampeonato.Remove(findInscricao);
                _context.SaveChanges();
            }
            return Task.CompletedTask;
        }

        public Task<InscricaoCampeonato> GetInscricaoByIdAsync(int id)
        {
            var findInscricao = _context.InscricoesCampeonato.Find(id);
            return Task.FromResult(findInscricao)!;
        }

        public Task<IEnumerable<InscricaoCampeonato>> GetInscricoesAsync()
        {
            return _context.InscricoesCampeonato != null
                ? Task.FromResult(_context.InscricoesCampeonato.AsEnumerable())
                : Task.FromResult(Enumerable.Empty<InscricaoCampeonato>());
        }

        public Task UpdateInscricaoAsync(InscricaoCampeonato inscricao)
        {
            var findInscricao = _context.InscricoesCampeonato.Find(inscricao.Id);
            if (findInscricao != null)
            {
                _context.Entry(findInscricao).CurrentValues.SetValues(inscricao);
                _context.SaveChanges();
            }
            return Task.CompletedTask;
        }
    }
}
