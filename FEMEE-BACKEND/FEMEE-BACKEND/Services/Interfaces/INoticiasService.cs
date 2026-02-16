using FEMEE_BACKEND.Models.Entities;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface INoticiasService
    {
        Task<IEnumerable<Noticia>> GetNoticiasAsync();
        Task<Noticia> GetNoticiaByIdAsync(int id);
        Task<Noticia> CreateNoticiaAsync(Noticia noticia);
        Task<Noticia> UpdateNoticiaAsync(int id, Noticia noticia);
        Task<bool> DeleteNoticiaAsync(int id);

        Task<Noticia> GetNoticiaBySlugAsync(string slug);
    }
}
