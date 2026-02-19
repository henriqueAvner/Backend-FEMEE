using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;

namespace FEMEE_BACKEND.Services
{
    public class NoticiasService : INoticiasService
    {
        private readonly INoticiaRepository _noticiaRepository;
        public NoticiasService(INoticiaRepository noticiaRepository)
        {
            _noticiaRepository = noticiaRepository;
        }

        public Task<Noticia> CreateNoticiaAsync(Noticia noticia)
        {
            try
            {
                // Validar campos obrigatórios
                if (string.IsNullOrWhiteSpace(noticia.Titulo))
                    throw new Exception("Título é obrigatório.");
                if (string.IsNullOrWhiteSpace(noticia.Slug))
                    throw new Exception("Slug é obrigatório.");
                if (string.IsNullOrWhiteSpace(noticia.Conteudo))
                    throw new Exception("Conteúdo é obrigatório.");
                if (noticia.AutorId <= 0)
                    throw new Exception("AutorId é obrigatório.");

                // Não permitir slug ou título duplicado
                var allNoticias = _noticiaRepository.GetAllAsync().Result;
                if (allNoticias.Any(n => n.Slug == noticia.Slug))
                    throw new Exception("Já existe uma notícia com este slug.");
                if (allNoticias.Any(n => n.Titulo == noticia.Titulo))
                    throw new Exception("Já existe uma notícia com este título.");

                noticia.DataPublicacao = DateTime.UtcNow;
                noticia.Publicada = true;
                noticia.NumeroComentarios = 0;
                noticia.Visualizacoes = 0;
                return _noticiaRepository.AddAsync(noticia);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao criar notícia: {ex.Message}", ex);
            }
        }

        public Task<bool> DeleteNoticiaAsync(int id)
        {
            try
            {
                var noticia = _noticiaRepository.GetByIdAsync(id).Result;
                if (noticia == null)
                    throw new Exception("Notícia não encontrada.");
                _noticiaRepository.DeleteAsync(id).Wait();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao deletar notícia: {ex.Message}", ex);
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

        public async Task<Noticia> UpdateNoticiaAsync(Noticia noticia)
        {
            try
            {
                var findNoticia = await _noticiaRepository.GetByIdAsync(noticia.Id);
                if (findNoticia == null)
                    throw new Exception("Notícia não encontrada.");

                // Não permitir slug ou título duplicado (exceto a própria)
                var allNoticias = await _noticiaRepository.GetAllAsync();
                if (allNoticias.Any(n => n.Id != noticia.Id && n.Slug == noticia.Slug))
                    throw new Exception("Já existe outra notícia com este slug.");
                if (allNoticias.Any(n => n.Id != noticia.Id && n.Titulo == noticia.Titulo))
                    throw new Exception("Já existe outra notícia com este título.");

                // Atualizar apenas campos permitidos
                findNoticia.Titulo = noticia.Titulo;
                findNoticia.Slug = noticia.Slug;
                findNoticia.Conteudo = noticia.Conteudo;
                findNoticia.Resumo = noticia.Resumo;
                findNoticia.Categoria = noticia.Categoria;
                findNoticia.ImagemUrl = noticia.ImagemUrl;
                findNoticia.Publicada = noticia.Publicada;
                findNoticia.DataPublicacao = noticia.DataPublicacao;
                await _noticiaRepository.UpdateAsync(findNoticia);
                return findNoticia;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar notícia: {ex.Message}", ex);
            }
        }
    }
}
