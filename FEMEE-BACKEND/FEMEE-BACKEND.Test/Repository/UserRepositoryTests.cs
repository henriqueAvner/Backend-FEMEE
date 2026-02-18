using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FEMEE_BACKEND.Test.Repository
{
    public class UserRepositoryTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsUser()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            await repo.AddAsync(user);
            await context.SaveChangesAsync();
            Assert.Single(context.Users);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesUser()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            await repo.AddAsync(user);
            await context.SaveChangesAsync();
            user.Nome = "NovoNome";
            await repo.UpdateAsync(user);
            await context.SaveChangesAsync();
            Assert.Equal("NovoNome", context.Users.First().Nome);
        }

        [Fact]
        public async Task DeleteAsync_RemovesUser()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            await repo.AddAsync(user);
            await context.SaveChangesAsync();
            await repo.DeleteAsync(user.Id);
            await context.SaveChangesAsync();
            Assert.Empty(context.Users);
        }
    }
}
