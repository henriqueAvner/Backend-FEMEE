using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test.Service
{
    public class TimeServiceTests
    {
        [Fact]
        public async Task CreateTimeAsync_Success()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Time>());
            repoMock.Setup(r => r.AddAsync(It.IsAny<Time>())).ReturnsAsync((Time t) => t);
            var service = new TimeService(repoMock.Object);
            var time = new Time { Nome = "Time A", Slug = "time-a" };
            var result = await service.CreateTimeAsync(time);
            Assert.Equal("Time A", result.Nome);
        }

        [Fact]
        public async Task CreateTimeAsync_NomeDuplicado_Throws()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Time> { new Time { Nome = "Time A", Slug = "time-a" } });
            var service = new TimeService(repoMock.Object);
            var time = new Time { Nome = "Time A", Slug = "outro-slug" };
            await Assert.ThrowsAsync<Exception>(() => service.CreateTimeAsync(time));
        }

        [Fact]
        public async Task GetAllTimesAsync_Success()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Time> { new Time { Nome = "Time A" } });
            var service = new TimeService(repoMock.Object);
            var result = await service.GetAllTimesAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task GetBySlugAsync_Success()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetBySlugAsync("time-a")).ReturnsAsync(new Time { Slug = "time-a" });
            var service = new TimeService(repoMock.Object);
            var result = await service.GetBySlugAsync("time-a");
            Assert.Equal("time-a", result.Slug);
        }

        [Fact]
        public async Task GetBySlugAsync_NotFound_Throws()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetBySlugAsync("notfound")).ThrowsAsync(new Exception("Time não encontrado."));
            var service = new TimeService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.GetBySlugAsync("notfound"));
        }

        [Fact]
        public async Task UpdateTimeAsync_Success()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Time { Id = 1, Nome = "Time A", Slug = "time-a" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Time> { new Time { Id = 1, Nome = "Time A", Slug = "time-a" } });
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<Time>())).Returns(Task.CompletedTask);
            var service = new TimeService(repoMock.Object);
            var time = new Time { Id = 1, Nome = "Novo Nome", Slug = "novo-slug" };
            var result = await service.UpdateTimeAsync(time, 1);
            Assert.Equal("Novo Nome", result.Nome);
        }

        [Fact]
        public async Task UpdateTimeAsync_NomeDuplicado_Throws()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Time { Id = 1, Nome = "Time A", Slug = "time-a" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Time> {
                new Time { Id = 1, Nome = "Time A", Slug = "time-a" },
                new Time { Id = 2, Nome = "Outro", Slug = "outro-slug" }
            });
            var service = new TimeService(repoMock.Object);
            var time = new Time { Id = 1, Nome = "Outro", Slug = "novo-slug" };
            await Assert.ThrowsAsync<Exception>(() => service.UpdateTimeAsync(time, 1));
        }

        [Fact]
        public async Task DeleteTimeAsync_Success()
        {
            var repoMock = new Mock<ITimeRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Time { Id = 1, Jogadores = new List<Jogador>(), InscricoesCampeonatos = new List<InscricaoCampeonato>() });
            repoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);
            var service = new TimeService(repoMock.Object);
            await service.DeleteTimeAsync(1, new Time());
            repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteTimeAsync_ComJogadoresAtivos_Throws()
        {
            var repoMock = new Mock<ITimeRepository>();
            var jogadores = new List<Jogador> { new Jogador { Status = FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo } };
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Time { Id = 1, Jogadores = jogadores, InscricoesCampeonatos = new List<InscricaoCampeonato>() });
            var service = new TimeService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.DeleteTimeAsync(1, new Time()));
        }
    }
}