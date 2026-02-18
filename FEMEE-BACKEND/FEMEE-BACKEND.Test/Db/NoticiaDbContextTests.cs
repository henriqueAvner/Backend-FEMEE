using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Xunit;

namespace FEMEE_BACKEND.Test.Db
{
    public class NoticiaDbContextTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public void CanInsertNoticiaIntoDatabase()
        {
            using var context = GetInMemoryContext();
            var noticia = new Noticia { Titulo = "Notícia 1", Slug = "noticia-1", Conteudo = "Conteúdo", AutorId = 1, DataPublicacao = DateTime.Now };
            context.Noticias.Add(noticia);
            context.SaveChanges();
            Assert.Single(context.Noticias);
        }

        [Fact]
        public void CanDeleteNoticia()
        {
            using var context = GetInMemoryContext();
            var noticia = new Noticia { Titulo = "Notícia 1", Slug = "noticia-1", Conteudo = "Conteúdo", AutorId = 1, DataPublicacao = DateTime.Now };
            context.Noticias.Add(noticia);
            context.SaveChanges();
            context.Noticias.Remove(noticia);
            context.SaveChanges();
            Assert.Empty(context.Noticias);
        }
    }
}
