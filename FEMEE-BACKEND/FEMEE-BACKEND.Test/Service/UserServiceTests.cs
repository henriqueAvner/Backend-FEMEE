using Xunit;
using Moq;
using FEMEE_BACKEND.Services;
using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Models.Enums;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test.Service
{
    public class UserServiceTests
    {
        [Fact]
        public async Task CreateUserAsync_Success()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());
            repoMock.Setup(r => r.AddAsync(It.IsAny<User>())).ReturnsAsync((User u) => u);
            var service = new UserService(repoMock.Object);
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", TipoUsuario = TipoUsuario.Administrador };
            var result = await service.CreateUserAsync(user);
            Assert.Equal("Teste", result.Nome);
        }

        [Fact]
        public async Task CreateUserAsync_EmailDuplicado_Throws()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(true);
            var service = new UserService(repoMock.Object);
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", TipoUsuario = TipoUsuario.Administrador };
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateUserAsync(user));
        }

        [Fact]
        public async Task GetUserByIdAsync_Success()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new User { Id = 1, Nome = "Teste" });
            var service = new UserService(repoMock.Object);
            var result = await service.GetUserByIdAsync(1);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetUserByIdAsync_NotFound_ReturnsNull()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((User)null);
            var service = new UserService(repoMock.Object);
            var result = await service.GetUserByIdAsync(2);
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUserAsync_Success()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new User { Id = 1, Nome = "Teste", Email = "a@a.com" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { new User { Id = 1, Nome = "Teste", Email = "a@a.com" } });
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
            var service = new UserService(repoMock.Object);
            var user = new User { Id = 1, Nome = "Novo", Email = "a@a.com", TipoUsuario = TipoUsuario.Administrador };
            var result = await service.UpdateUserAsync(user);
            Assert.Equal("Novo", result.Nome);
        }

        [Fact]
        public async Task UpdateUserAsync_EmailDuplicado_Throws()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new User { Id = 1, Nome = "Teste", Email = "a@a.com" });
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> {
                new User { Id = 1, Nome = "Teste", Email = "a@a.com" },
                new User { Id = 2, Nome = "Outro", Email = "b@b.com" }
            });
            var service = new UserService(repoMock.Object);
            var user = new User { Id = 1, Nome = "Novo", Email = "b@b.com", TipoUsuario = TipoUsuario.Administrador };
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateUserAsync(user));
        }

        [Fact]
        public async Task DeleteUserAsync_Success()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new User { Id = 1 });
            repoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);
            var service = new UserService(repoMock.Object);
            await service.DeleteUserAsync(1);
            repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteUserAsync_NotFound_Throws()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((User)null);
            var service = new UserService(repoMock.Object);
            await Assert.ThrowsAsync<Exception>(() => service.DeleteUserAsync(1));
        }

        [Fact]
        public async Task GetUserByEmailAsync_Success()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.GetByEmailAsync("a@a.com")).ReturnsAsync(new User { Email = "a@a.com" });
            var service = new UserService(repoMock.Object);
            var result = await service.GetUserByEmailAsync("a@a.com");
            Assert.NotNull(result);
            Assert.Equal("a@a.com", result.Email);
        }

        [Fact]
        public async Task EmailExistsAsync_ReturnsTrue()
        {
            var repoMock = new Mock<IUserRepository>();
            repoMock.Setup(r => r.EmailExistsAsync("a@a.com")).ReturnsAsync(true);
            var service = new UserService(repoMock.Object);
            var exists = await service.EmailExistsAsync("a@a.com");
            Assert.True(exists);
        }
    }
}