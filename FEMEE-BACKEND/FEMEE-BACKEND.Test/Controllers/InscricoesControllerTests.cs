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
    public class InscricoesControllerTests
    {
        [Fact]
        public async Task GetById_ReturnsInscricao_WhenExists()
        {
            var mockService = new Mock<IInscricoesService>();
            mockService.Setup(s => s.GetInscricaoByIdAsync(1)).ReturnsAsync(new InscricaoCampeonato { Id = 1, CampeonatoId = 1, TimeId = 2, StatusInscricao = FEMEE_BACKEND.Models.Enums.StatusInscricao.Pendente });
            var controller = new InscricoesController(mockService.Object);

            var result = await controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inscricao = Assert.IsType<InscricaoDTO>(okResult.Value);
            Assert.Equal(1, inscricao.Id);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNotExists()
        {
            var mockService = new Mock<IInscricoesService>();
            mockService.Setup(s => s.GetInscricaoByIdAsync(2)).ReturnsAsync((InscricaoCampeonato?)null);
            var controller = new InscricoesController(mockService.Object);

            var result = await controller.GetById(2);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
