using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Models.Enums;


namespace FEMEE_BACKEND.Test.Service
{
    public class InscricoesServiceTests
    {
        [Fact]
        public async Task CreateInscricaoAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            var campeonato = new Campeonato { Id = 1, Status = FEMEE_BACKEND.Models.Enums.StatusCampeonato.Open, DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 2 };
            campeonatoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(campeonato);
            inscricaoRepoMock.Setup(r => r.GetInscricoesAsync()).ReturnsAsync(new List<InscricaoCampeonato>());
            inscricaoRepoMock.Setup(r => r.AddInscricaoAsync(It.IsAny<InscricaoCampeonato>())).Returns(Task.CompletedTask);
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var inscricao = new InscricaoCampeonato { CampeonatoId = 1, TimeId = 1 };
            var result = await service.CreateInscricaoAsync(inscricao);
            Assert.Equal(1, result.CampeonatoId);
            Assert.Equal(FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente, result.StatusInscricao);
        }

        [Fact]
        public async Task CreateInscricaoAsync_CampeonatoFechado_Throws()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            var campeonato = new Campeonato { Id = 1, Status = StatusCampeonato.Closed, DataLimiteInscricao = DateTime.UtcNow.AddDays(1), NumeroVagas = 2 };
            campeonatoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(campeonato);
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var inscricao = new InscricaoCampeonato { CampeonatoId = 1, TimeId = 1 };
            await Assert.ThrowsAsync<Exception>(() => service.CreateInscricaoAsync(inscricao));
        }

        [Fact]
        public async Task DeleteInscricaoAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1, CampeonatoId = 1, StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente });
            campeonatoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, DataInicio = DateTime.UtcNow.AddDays(1) });
            inscricaoRepoMock.Setup(r => r.DeleteInscricaoAsync(1)).Returns(Task.CompletedTask);
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var result = await service.DeleteInscricaoAsync(1);
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteInscricaoAsync_Aprovada_Throws()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1, CampeonatoId = 1, StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Aprovada });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.DeleteInscricaoAsync(1));
        }

        [Fact]
        public async Task GetInscricaoByIdAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1 });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var result = await service.GetInscricaoByIdAsync(1);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetInscricaoByIdAsync_NotFound_Throws()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync((InscricaoCampeonato)null);
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.GetInscricaoByIdAsync(1));
        }

        [Fact]
        public async Task GetInscricoesAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricoesAsync()).ReturnsAsync(new List<InscricaoCampeonato> { new InscricaoCampeonato { Id = 1 } });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var result = await service.GetInscricoesAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task GetInscricoesByCampeonatoIdAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricoesAsync()).ReturnsAsync(new List<InscricaoCampeonato> { new InscricaoCampeonato { CampeonatoId = 1 } });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var result = await service.GetInscricoesByCampeonatoIdAsync(1);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetInscricoesByTimeIdAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricoesAsync()).ReturnsAsync(new List<InscricaoCampeonato> { new InscricaoCampeonato { TimeId = 1 } });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var result = await service.GetInscricoesByTimeIdAsync(1);
            Assert.Single(result);
        }

        [Fact]
        public async Task UpdateInscricaoAsync_Success()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1, CampeonatoId = 1, StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente });
            campeonatoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Campeonato { Id = 1, DataInicio = DateTime.UtcNow.AddDays(1) });
            inscricaoRepoMock.Setup(r => r.UpdateInscricaoAsync(It.IsAny<InscricaoCampeonato>())).Returns(Task.CompletedTask);
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var inscricao = new InscricaoCampeonato { StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente };
            var result = await service.UpdateInscricaoAsync(1, inscricao);
            Assert.Equal(FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente, result.StatusInscricao);
        }

        [Fact]
        public async Task UpdateInscricaoAsync_Aprovada_Throws()
        {
            var inscricaoRepoMock = new Mock<IInscricaoCampeonatoRepository>();
            var campeonatoRepoMock = new Mock<ICampeonatoRepository>();
            inscricaoRepoMock.Setup(r => r.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1, CampeonatoId = 1, StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Aprovada });
            var service = new InscricoesService(inscricaoRepoMock.Object, campeonatoRepoMock.Object);
            var inscricao = new InscricaoCampeonato { StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Aprovada };
            await Assert.ThrowsAsync<Exception>(() => service.UpdateInscricaoAsync(1, inscricao));
        }
    }
}