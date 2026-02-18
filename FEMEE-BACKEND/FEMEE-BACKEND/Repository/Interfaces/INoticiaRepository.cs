using FEMEE_BACKEND.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Repository.Interfaces
{
    public interface INoticiaRepository
    {
        Task<IEnumerable<Noticia>> GetAllAsync();
        Task<Noticia> AddAsync(Noticia noticia);
        Task<Noticia> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<Noticia> GetNoticiaBySlugAsync(string slug);
        Task UpdateAsync(Noticia noticia);
    }
}
