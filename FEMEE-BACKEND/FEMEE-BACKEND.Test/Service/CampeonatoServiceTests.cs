using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test.Service
{
    public class CampeonatoServiceTests
    {
        [Fact]
        public async Task AddAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Campeonato, bool>>>())).ReturnsAsync(new List<Campeonato>());
            repoMock.Setup(r => r.AddAsync(It.IsAny<Campeonato>())).ReturnsAsync((Campeonato c) => c);
            var service = new CampeonatoService(repoMock.Object);
            var campeonato = new Campeonato { Titulo = "Novo", DataInicio = DateTime.UtcNow.AddDays(2), DataFim = DateTime.UtcNow.AddDays(3), DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 4 };
            await service.AddAsync(campeonato);
            repoMock.Verify(r => r.AddAsync(It.IsAny<Campeonato>()), Times.Once);
        }

        [Fact]
        public async Task AddAsync_TituloDuplicado_Throws()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Campeonato, bool>>>())).ReturnsAsync(new List<Campeonato> { new Campeonato { Titulo = "Novo" } });
            var service = new CampeonatoService(repoMock.Object);
            var campeonato = new Campeonato { Titulo = "Novo", DataInicio = DateTime.UtcNow.AddDays(2), DataFim = DateTime.UtcNow.AddDays(3), DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 4 };
            await Assert.ThrowsAsync<Exception>(() => service.AddAsync(campeonato));
        }

        [Fact]
        public async Task GetAllAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Campeonato> { new Campeonato { Id = 1 } });
            var service = new CampeonatoService(repoMock.Object);
            var result = await service.GetAllAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task GetByIdAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1 });
            var service = new CampeonatoService(repoMock.Object);
            var result = await service.GetByIdAsync(1);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_NotFound_Throws()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Campeonato)null);
            var service = new CampeonatoService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.GetByIdAsync(1));
        }

        [Fact]
        public async Task GetCampeonatosAtivosAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Campeonato, bool>>>())).ReturnsAsync(new List<Campeonato> { new Campeonato { Status = StatusCampeonato.Open } });
            var service = new CampeonatoService(repoMock.Object);
            var result = await service.GetCampeonatosAtivosAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task RemoveAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, Status = StatusCampeonato.Open });
            repoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);
            var service = new CampeonatoService(repoMock.Object);
            await service.RemoveAsync(1);
            repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task RemoveAsync_EmAndamento_Throws()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, Status = StatusCampeonato.InProgress });
            var service = new CampeonatoService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.RemoveAsync(1));
        }

        [Fact]
        public async Task UpdateAsync_Success()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, Status = StatusCampeonato.Open, NumeroInscritos = 2 });
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<Campeonato>())).Returns(Task.CompletedTask);
            var service = new CampeonatoService(repoMock.Object);
            var campeonato = new Campeonato { Id = 1, Status = StatusCampeonato.Open, DataInicio = DateTime.UtcNow.AddDays(2), DataFim = DateTime.UtcNow.AddDays(3), DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 4, NumeroInscritos = 2 };
            await service.UpdateAsync(campeonato);
            repoMock.Verify(r => r.UpdateAsync(It.IsAny<Campeonato>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_Finalizado_Throws()
        {
            var repoMock = new Mock<ICampeonatoRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, Status = StatusCampeonato.Closed });
            var service = new CampeonatoService(repoMock.Object);
            var campeonato = new Campeonato { Id = 1, Status = StatusCampeonato.Closed, DataInicio = DateTime.UtcNow.AddDays(2), DataFim = DateTime.UtcNow.AddDays(3), DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 4, NumeroInscritos = 2 };
            await Assert.ThrowsAsync<Exception>(() => service.UpdateAsync(campeonato));
        }
    }
}