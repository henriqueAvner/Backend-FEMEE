using FEMEE_BACKEND.Controllers;
using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Models.Enums;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FEMEE_BACKEND.Test.Controllers
{
    public class CampeonatosControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsList()
        {
            var mockService = new Mock<ICampeonatoService>();
            mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Campeonato> { new Campeonato { Id = 1, Titulo = "Camp1", Status = StatusCampeonato.Open } });
            var controller = new CampeonatosController(mockService.Object);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<CampeonatoDTO>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNotExists()
        {
            var mockService = new Mock<ICampeonatoService>();
            mockService.Setup(s => s.GetByIdAsync(2)).ReturnsAsync((Campeonato?)null);
            var controller = new CampeonatosController(mockService.Object);

            var result = await controller.GetById(2);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
