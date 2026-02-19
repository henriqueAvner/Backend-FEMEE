using FEMEE_BACKEND.Controllers;
using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FEMEE_BACKEND.Test.Controllers
{
    public class RankingControllerTests
    {
        [Fact]
        public async Task GetRanking_ReturnsList()
        {
            var mockService = new Mock<IRankingService>();
            mockService.Setup(s => s.GetRankingGeralAsync()).ReturnsAsync(new List<Time> { new Time { Nome = "Time X", Pontos = 100 } });
            var controller = new RankingController(mockService.Object);

            var result = await controller.GetRanking();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsAssignableFrom<IEnumerable<RankingDTO>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetRankingByCampeonato_ReturnsList()
        {
            var mockService = new Mock<IRankingService>();
            mockService.Setup(s => s.GetRankingCampeonatoAsync(1)).ReturnsAsync(new List<Time> { new Time { Nome = "Time Y", Pontos = 200 } });
            var controller = new RankingController(mockService.Object);

            var result = await controller.GetRankingByCampeonato(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsAssignableFrom<IEnumerable<RankingDTO>>(okResult.Value);
            Assert.Single(list);
        }
    }
}
