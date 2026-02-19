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
    public class NoticiasControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsPagedList()
        {
            var mockService = new Mock<INoticiasService>();
            mockService.Setup(s => s.GetNoticiasAsync()).ReturnsAsync(new List<Noticia> { new Noticia { Id = 1, Titulo = "Notícia 1", Conteudo = "Conteúdo", Slug = "noticia-1" } });
            var controller = new NoticiasController(mockService.Object);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var paged = Assert.IsType<NoticiaPagedDTO>(okResult.Value);
            Assert.Single(paged.Data);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNotExists()
        {
            var mockService = new Mock<INoticiasService>();
            mockService.Setup(s => s.GetNoticiaByIdAsync(2)).ReturnsAsync((Noticia?)null);
            var controller = new NoticiasController(mockService.Object);

            var result = await controller.GetById(2);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
