using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;

namespace FEMEE_BACKEND.Test
{
    public class RepositoryExtraTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsCorrectPage()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            for (int i = 1; i <= 30; i++)
            {
                await repo.AddAsync(new User { Nome = $"User{i}", Email = $"user{i}@mail.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now });
            }
            await context.SaveChangesAsync();
            var page = await repo.GetPagedAsync(2, 10);
            Assert.Equal(10, page.Count());
            Assert.Contains(page, u => u.Nome == "User11");
        }

        [Fact]
        public async Task GetPagedAsync_PageOutOfRange_ReturnsEmpty()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var page = await repo.GetPagedAsync(5, 10);
            Assert.Empty(page);
        }

        [Fact]
        public async Task FindAsync_ReturnsMatchingEntities()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            await repo.AddAsync(new User { Nome = "A", Email = "a@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now });
            await repo.AddAsync(new User { Nome = "B", Email = "b@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now });
            await context.SaveChangesAsync();
            var result = await repo.FindAsync(u => u.Nome == "A");
            Assert.Single(result);
            Assert.Equal("A", result.First().Nome);
        }

        [Fact]
        public async Task FindAsync_NoMatch_ReturnsEmpty()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            await repo.AddAsync(new User { Nome = "A", Email = "a@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now });
            await context.SaveChangesAsync();
            var result = await repo.FindAsync(u => u.Nome == "Z");
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsEntity()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var user = new User { Nome = "A", Email = "a@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            await repo.AddAsync(user);
            await context.SaveChangesAsync();
            var found = await repo.GetByIdAsync(user.Id);
            Assert.NotNull(found);
            Assert.Equal("A", found.Nome);
        }

        [Fact]
        public async Task GetByIdAsync_NotFound_ReturnsNull()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var found = await repo.GetByIdAsync(999);
            Assert.Null(found);
        }

        [Fact]
        public async Task AddRangeAsync_AddsEntities()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            var users = new List<User> {
                new User { Nome = "A", Email = "a@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now },
                new User { Nome = "B", Email = "b@mail.com", Senha = "123", Telefone = "123", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now }
            };
            await repo.AddRangeAsync(users);
            await context.SaveChangesAsync();
            Assert.Equal(2, context.Users.Count());
        }

        [Fact]
        public async Task AddRangeAsync_Null_Throws()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<User>(context);
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await repo.AddRangeAsync(null));
        }
    }
}
