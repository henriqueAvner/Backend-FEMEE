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
    public class TimesControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsList()
        {
            var mockService = new Mock<ITimeService>();
            mockService.Setup(s => s.GetAllTimesAsync()).ReturnsAsync(new List<Time> { new Time { Id = 1, Nome = "Time1", Slug = "time1" } });
            var controller = new TimesController(mockService.Object);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<TimeDTO>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNotExists()
        {
            var mockService = new Mock<ITimeService>();
            mockService.Setup(s => s.GetTimeByIdAsync(2)).ReturnsAsync((Time?)null);
            var controller = new TimesController(mockService.Object);

            var result = await controller.GetById(2);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
