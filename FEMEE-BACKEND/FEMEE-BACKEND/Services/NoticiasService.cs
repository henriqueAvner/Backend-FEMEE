using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class NoticiasService : INoticiasService
    {
        private readonly NoticiaRepository _noticiaRepository;
        public NoticiasService(FemeeContext context)
        {
            _noticiaRepository = new NoticiaRepository(context);
        }

        public Task<Noticia> CreateNoticiaAsync(Noticia noticia)
        {
            try
            {
                return _noticiaRepository.AddAsync(noticia);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao criar notícia: {ex.Message}");
                throw;
            }
        }

        public Task<bool> DeleteNoticiaAsync(int id)
        {
            try
            {
                return _noticiaRepository.DeleteAsync(id).ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"Erro ao deletar notícia: {task.Exception?.Message}");
                        return false;
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao deletar notícia: {ex.Message}");
                throw;
            }
        }

        public Task<Noticia> GetNoticiaByIdAsync(int id)
        {
            try
            {
                return _noticiaRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter notícia por ID: {ex.Message}");
                throw;
            }
        }

        public Task<Noticia> GetNoticiaBySlugAsync(string slug)
        {
            try
            {
                return _noticiaRepository.GetNoticiaBySlugAsync(slug);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter notícia por slug: {ex.Message}");
                throw;
            }
        }

        public Task<IEnumerable<Noticia>> GetNoticiasAsync()
        {
            try
            {
                return _noticiaRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter notícias: {ex.Message}");
                throw;
            }
        }

        public async Task<Noticia> UpdateNoticiaAsync(int id, Noticia noticia)
        {
            try
            {
                var findNoticia = await _noticiaRepository.GetByIdAsync(id);
                if (findNoticia == null)
                {
                    throw new Exception("Notícia não encontrada");
                }
                await _noticiaRepository.UpdateAsync(noticia);
                return noticia;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar notícia: {ex.Message}");
                throw;
            }
        }
    }
}
