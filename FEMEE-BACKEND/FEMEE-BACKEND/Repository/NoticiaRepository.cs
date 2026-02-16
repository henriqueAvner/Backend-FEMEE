using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FEMEE_BACKEND.Repository
{
    public class NoticiaRepository : IGenericRepository<Noticia>
    {
        private readonly FemeeContext _context; 
        public NoticiaRepository(FemeeContext context)
        {
            _context = context;
        }

        public async Task<Noticia> AddAsync(Noticia entity)
        {
            await _context.Set<Noticia>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<Noticia>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Noticia>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Noticia?> GetNoticiaBySlugAsync(string slug)
        {
            return await _context.Set<Noticia>().FirstOrDefaultAsync(n => n.Slug == slug);
        }

        public async Task<IEnumerable<Noticia>> FindAsync(Expression<Func<Noticia, bool>> predicate)
        {
            return await _context.Set<Noticia>().Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<Noticia>> GetAllAsync()
        {
            return await _context.Set<Noticia>().ToListAsync();
        }

        public async Task<Noticia?> GetByIdAsync(int id)
        {
            return await _context.Set<Noticia>().FindAsync(id);
        }

        public async Task UpdateAsync(Noticia entity)
        {
            _context.Set<Noticia>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
