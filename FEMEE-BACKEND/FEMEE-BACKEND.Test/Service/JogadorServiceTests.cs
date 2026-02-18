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
    public class JogadorServiceTests
    {
        [Fact]
        public async Task CreateJogadorAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetByNickNameAsync("nick1")).ReturnsAsync((Jogador)null);
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Jogador>());
            repoMock.Setup(r => r.AddAsync(It.IsAny<Jogador>())).ReturnsAsync((Jogador j) => j);
            var service = new JogadorService(repoMock.Object);
            var jogador = new Jogador { NickName = "nick1", UserId = 1 };
            var result = await service.CreateJogadorAsync(jogador);
            Assert.Equal("nick1", result.NickName);
            Assert.Equal(StatusJogador.Ativo, result.Status);
        }

        [Fact]
        public async Task CreateJogadorAsync_NickDuplicado_Throws()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetByNickNameAsync("nick1")).ReturnsAsync(new Jogador { NickName = "nick1" });
            var service = new JogadorService(repoMock.Object);
            var jogador = new Jogador { NickName = "nick1", UserId = 2 };
            await Assert.ThrowsAsync<Exception>(() => service.CreateJogadorAsync(jogador));
        }

        [Fact]
        public async Task DeleteJogadorAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetPlayerAsync(1)).ReturnsAsync(new Jogador { Id = 1, Status = StatusJogador.Inativo });
            repoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);
            var service = new JogadorService(repoMock.Object);
            var result = await service.DeleteJogadorAsync(1);
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteJogadorAsync_StatusAtivo_Throws()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetPlayerAsync(1)).ReturnsAsync(new Jogador { Id = 1, Status = StatusJogador.Ativo });
            var service = new JogadorService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.DeleteJogadorAsync(1));
        }

        [Fact]
        public async Task GetAllJogadoresAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Jogador> { new Jogador { Id = 1 } });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetAllJogadoresAsync();
            Assert.Single(result);
        }

        [Fact]
        public async Task GetByFuncaoAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetByFuncaoAsync(FuncaoJogador.Jogador)).ReturnsAsync(new List<Jogador> { new Jogador { Funcao = FuncaoJogador.Jogador } });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetByFuncaoAsync(FuncaoJogador.Jogador);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetByNickNameAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetByNickNameAsync("nick1")).ReturnsAsync(new Jogador { NickName = "nick1" });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetByNickNameAsync("nick1");
            Assert.Equal("nick1", result.NickName);
        }

        [Fact]
        public async Task GetJogadorByIdAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetPlayerAsync(1)).ReturnsAsync(new Jogador { Id = 1 });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetJogadorByIdAsync(1);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetJogadoresAtivosAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetJogadoresAtivosAsync(1)).ReturnsAsync(new List<Jogador> { new Jogador { Status = StatusJogador.Ativo } });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetJogadoresAtivosAsync(1);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetJogadoresByTimeIdAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetJogadoresByTimeIdAsync(1)).ReturnsAsync(new List<Jogador> { new Jogador { TimeId = 1 } });
            var service = new JogadorService(repoMock.Object);
            var result = await service.GetJogadoresByTimeIdAsync(1);
            Assert.Single(result);
        }

        [Fact]
        public async Task UpdateJogadorAsync_Success()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetPlayerAsync(1)).ReturnsAsync(new Jogador { Id = 1, NickName = "nick1" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Jogador> { new Jogador { Id = 1, NickName = "nick1" } });
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<Jogador>())).Returns(Task.CompletedTask);
            var service = new JogadorService(repoMock.Object);
            var jogador = new Jogador { Id = 1, NickName = "nick1" };
            var result = await service.UpdateJogadorAsync(jogador);
            Assert.Equal("nick1", result.NickName);
        }

        [Fact]
        public async Task UpdateJogadorAsync_NickDuplicado_Throws()
        {
            var repoMock = new Mock<IJogadorRepository>();
            repoMock.Setup(r => r.GetPlayerAsync(1)).ReturnsAsync(new Jogador { Id = 1, NickName = "nick1" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Jogador> {
                new Jogador { Id = 1, NickName = "nick1" },
                new Jogador { Id = 2, NickName = "nick2" }
            });
            var service = new JogadorService(repoMock.Object);
            var jogador = new Jogador { Id = 1, NickName = "nick2" };
            await Assert.ThrowsAsync<Exception>(() => service.UpdateJogadorAsync(jogador));
        }
    }
}