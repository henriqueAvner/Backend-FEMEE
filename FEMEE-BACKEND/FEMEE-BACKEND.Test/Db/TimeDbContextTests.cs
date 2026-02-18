using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Xunit;

namespace FEMEE_BACKEND.Test.Db
{
    public class TimeDbContextTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public void CanInsertTimeIntoDatabase()
        {
            using var context = GetInMemoryContext();
            var time = new Time { Nome = "Time A", Slug = "time-a", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            context.Times.Add(time);
            context.SaveChanges();
            Assert.Single(context.Times);
        }

        [Fact]
        public void CanDeleteTime()
        {
            using var context = GetInMemoryContext();
            var time = new Time { Nome = "Time A", Slug = "time-a", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            context.Times.Add(time);
            context.SaveChanges();
            context.Times.Remove(time);
            context.SaveChanges();
            Assert.Empty(context.Times);
        }
    }
}
