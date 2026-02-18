using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FEMEE_BACKEND.Test.Repository
{
    public class NoticiaRepositoryTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsNoticia()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Noticia>(context);
            var noticia = new Noticia { Titulo = "Notícia 1", Slug = "noticia-1", Conteudo = "Conteúdo", AutorId = 1, DataPublicacao = DateTime.Now };
            await repo.AddAsync(noticia);
            await context.SaveChangesAsync();
            Assert.Single(context.Noticias);
        }

        [Fact]
        public async Task DeleteAsync_RemovesNoticia()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Noticia>(context);
            var noticia = new Noticia { Titulo = "Notícia 1", Slug = "noticia-1", Conteudo = "Conteúdo", AutorId = 1, DataPublicacao = DateTime.Now };
            await repo.AddAsync(noticia);
            await context.SaveChangesAsync();
            await repo.DeleteAsync(noticia.Id);
            await context.SaveChangesAsync();
            Assert.Empty(context.Noticias);
        }
    }
}
