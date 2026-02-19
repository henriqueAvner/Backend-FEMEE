using FEMEE_BACKEND.Controllers;
using FEMEE_BACKEND.Controllers.DTOs;
using FEMEE_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FEMEE_BACKEND.Test.Controllers
{
    public class UsersControllerTests
    {
        [Fact]
        public async Task GetById_ReturnsUser_WhenUserExists()
        {
            var mockService = new Mock<IUserService>();
            mockService.Setup(s => s.GetUserByIdAsync(1)).ReturnsAsync(new FEMEE_BACKEND.Models.Entities.User { Id = 1, Nome = "Teste", Email = "teste@exemplo.com", TipoUsuario = FEMEE_BACKEND.Models.Enums.TipoUsuario.Usuario });
            var controller = new UsersController(mockService.Object);

            var result = await controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var user = Assert.IsType<UserDTO>(okResult.Value);
            Assert.Equal(1, user.Id);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
        {
            var mockService = new Mock<IUserService>();
            mockService.Setup(s => s.GetUserByIdAsync(2)).ReturnsAsync((FEMEE_BACKEND.Models.Entities.User?)null);
            var controller = new UsersController(mockService.Object);

            var result = await controller.GetById(2);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenUpdateIsSuccessful()
        {
            var mockService = new Mock<IUserService>();
            mockService.Setup(s => s.GetUserByIdAsync(1)).ReturnsAsync(new FEMEE_BACKEND.Models.Entities.User { Id = 1, Nome = "Teste", Email = "teste@exemplo.com", TipoUsuario = FEMEE_BACKEND.Models.Enums.TipoUsuario.Usuario });
            mockService.Setup(s => s.UpdateUserAsync(It.IsAny<FEMEE_BACKEND.Models.Entities.User>())).ReturnsAsync(new FEMEE_BACKEND.Models.Entities.User());
            var controller = new UsersController(mockService.Object);
            var dto = new UserUpdateDTO { Name = "Novo Nome", Email = "novo@exemplo.com" };

            var result = await controller.Update(1, dto);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenUserDoesNotExist()
        {
            var mockService = new Mock<IUserService>();
            mockService.Setup(s => s.GetUserByIdAsync(2)).ReturnsAsync((FEMEE_BACKEND.Models.Entities.User?)null);
            var controller = new UsersController(mockService.Object);
            var dto = new UserUpdateDTO { Name = "Novo Nome", Email = "novo@exemplo.com" };

            var result = await controller.Update(2, dto);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
