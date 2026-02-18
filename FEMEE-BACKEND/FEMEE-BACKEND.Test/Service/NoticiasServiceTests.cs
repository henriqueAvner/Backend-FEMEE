using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Repository.Context;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test.Service
{
    public class NoticiasServiceTests
    {
        private Mock<INoticiaRepository> GetRepositoryMock()
        {
            return new Mock<INoticiaRepository>();
        }

        [Fact]
        public async Task CreateNoticiaAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Noticia>());
            repoMock.Setup(r => r.AddAsync(It.IsAny<Noticia>())).ReturnsAsync((Noticia n) => n);
            var service = new NoticiasService(repoMock.Object);
            var noticia = new Noticia { Titulo = "Titulo", Slug = "slug", Conteudo = "conteudo", AutorId = 1 };
            var result = await service.CreateNoticiaAsync(noticia);
            Assert.Equal("Titulo", result.Titulo);
            Assert.True(result.Publicada);
        }

        [Fact]
        public async Task CreateNoticiaAsync_TituloDuplicado_Throws()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Noticia> { new Noticia { Titulo = "Titulo", Slug = "slug2" } });
            var service = new NoticiasService(repoMock.Object);
            var noticia = new Noticia { Titulo = "Titulo", Slug = "slug", Conteudo = "conteudo", AutorId = 1 };
            await Assert.ThrowsAsync<Exception>(() => service.CreateNoticiaAsync(noticia));
        }

        [Fact]
        public async Task DeleteNoticiaAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Noticia { Id = 1 });
            repoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);
            var service = new NoticiasService(repoMock.Object);
            var result = await service.DeleteNoticiaAsync(1);
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteNoticiaAsync_NotFound_Throws()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Noticia)null);
            var service = new NoticiasService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.DeleteNoticiaAsync(1));
        }

        [Fact]
        public async Task GetNoticiaByIdAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Noticia { Id = 1 });
            var service = new NoticiasService(repoMock.Object);
            var result = await service.GetNoticiaByIdAsync(1);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetNoticiaBySlugAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetNoticiaBySlugAsync("slug")).ReturnsAsync(new Noticia { Slug = "slug" });
            var service = new NoticiasService(repoMock.Object);
            var result = await service.GetNoticiaBySlugAsync("slug");
            Assert.Equal("slug", result.Slug);
        }

        [Fact]
        public async Task GetNoticiasAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Noticia> { new Noticia { Id = 1 } });
            var service = new NoticiasService(repoMock.Object);
            var result = await service.GetNoticiasAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task UpdateNoticiaAsync_Success()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Noticia { Id = 1, Titulo = "Old", Slug = "old" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Noticia> { new Noticia { Id = 1, Titulo = "Old", Slug = "old" } });
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<Noticia>())).Returns(Task.CompletedTask);
            var service = new NoticiasService(repoMock.Object);
            var noticia = new Noticia { Titulo = "Novo", Slug = "novo", Conteudo = "conteudo" };
            var result = await service.UpdateNoticiaAsync(1, noticia);
            Assert.Equal("Novo", result.Titulo);
        }

        [Fact]
        public async Task UpdateNoticiaAsync_TituloDuplicado_Throws()
        {
            var repoMock = GetRepositoryMock();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Noticia { Id = 1, Titulo = "Old", Slug = "old" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Noticia> {
                new Noticia { Id = 1, Titulo = "Old", Slug = "old" },
                new Noticia { Id = 2, Titulo = "Novo", Slug = "novo" }
            });
            var service = new NoticiasService(repoMock.Object);
            var noticia = new Noticia { Titulo = "Novo", Slug = "novo", Conteudo = "conteudo" };
            await Assert.ThrowsAsync<Exception>(() => service.UpdateNoticiaAsync(1, noticia));
        }
    }
}