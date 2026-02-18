using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test.Service
{
    public class RankingServiceTests
    {
        [Fact]
        public async Task GetRankingGeralAsync_Success()
        {
            var times = new List<Time>
            {
                new Time { Nome = "Time A", Pontos = 10, Vitorias = 3 },
                new Time { Nome = "Time B", Pontos = 15, Vitorias = 5 },
                new Time { Nome = "Time C", Pontos = 10, Vitorias = 4 }
            };
            var timeServiceMock = new Mock<ITimeService>();
            timeServiceMock.Setup(s => s.GetAllTimesAsync()).ReturnsAsync(times);
            var service = new RankingService(timeServiceMock.Object);
            var result = (await service.GetRankingGeralAsync()).ToList();
            Assert.Equal(3, result.Count);
            Assert.Equal("Time B", result[0].Nome);
            Assert.Equal(1, result[0].PosicaoRanking);
            Assert.Equal("Time C", result[1].Nome); // Mais vitorias que Time A
            Assert.Equal(2, result[1].PosicaoRanking);
            Assert.Equal("Time A", result[2].Nome);
            Assert.Equal(3, result[2].PosicaoRanking);
        }

        [Fact]
        public async Task GetRankingGeralAsync_NenhumTime_Throws()
        {
            var timeServiceMock = new Mock<ITimeService>();
            timeServiceMock.Setup(s => s.GetAllTimesAsync()).ReturnsAsync(new List<Time>());
            var service = new RankingService(timeServiceMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.GetRankingGeralAsync());
        }

        [Fact]
        public async Task GetRankingCampeonatoAsync_Success()
        {
            var times = new List<Time>
            {
                new Time { Nome = "Time X", Pontos = 8, Vitorias = 2 },
                new Time { Nome = "Time Y", Pontos = 12, Vitorias = 4 }
            };
            var timeServiceMock = new Mock<ITimeService>();
            timeServiceMock.Setup(s => s.GetTimesByCampeonatoIdAsync(1)).ReturnsAsync(times);
            var service = new RankingService(timeServiceMock.Object);
            var result = (await service.GetRankingCampeonatoAsync(1)).ToList();
            Assert.Equal(2, result.Count);
            Assert.Equal("Time Y", result[0].Nome);
            Assert.Equal(1, result[0].PosicaoRanking);
            Assert.Equal("Time X", result[1].Nome);
            Assert.Equal(2, result[1].PosicaoRanking);
        }

        [Fact]
        public async Task GetRankingCampeonatoAsync_NenhumTime_Throws()
        {
            var timeServiceMock = new Mock<ITimeService>();
            timeServiceMock.Setup(s => s.GetTimesByCampeonatoIdAsync(1)).ReturnsAsync(new List<Time>());
            var service = new RankingService(timeServiceMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.GetRankingCampeonatoAsync(1));
        }
    }
}