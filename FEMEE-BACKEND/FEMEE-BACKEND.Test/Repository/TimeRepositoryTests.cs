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
    public class TimeRepositoryTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsTime()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Time>(context);
            var time = new Time { Nome = "Time A", Slug = "time-a", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            await repo.AddAsync(time);
            await context.SaveChangesAsync();
            Assert.Single(context.Times);
        }

        [Fact]
        public async Task DeleteAsync_RemovesTime()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Time>(context);
            var time = new Time { Nome = "Time A", Slug = "time-a", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            await repo.AddAsync(time);
            await context.SaveChangesAsync();
            await repo.DeleteAsync(time.Id);
            await context.SaveChangesAsync();
            Assert.Empty(context.Times);
        }
    }
}
