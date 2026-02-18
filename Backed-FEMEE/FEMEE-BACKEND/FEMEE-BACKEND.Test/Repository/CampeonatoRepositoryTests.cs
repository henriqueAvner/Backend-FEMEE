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
    public class CampeonatoRepositoryTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsCampeonato()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Campeonato>(context);
            var camp = new Campeonato { Titulo = "Camp1", DataInicio = DateTime.Now, DataFim = DateTime.Now, DataLimiteInscricao = DateTime.Now, Local = "Local", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            await repo.AddAsync(camp);
            await context.SaveChangesAsync();
            Assert.Single(context.Campeonatos);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesCampeonato()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Campeonato>(context);
            var camp = new Campeonato { Titulo = "Camp1", DataInicio = DateTime.Now, DataFim = DateTime.Now, DataLimiteInscricao = DateTime.Now, Local = "Local", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            await repo.AddAsync(camp);
            await context.SaveChangesAsync();
            camp.Titulo = "NovoTitulo";
            await repo.UpdateAsync(camp);
            await context.SaveChangesAsync();
            Assert.Equal("NovoTitulo", context.Campeonatos.First().Titulo);
        }

        [Fact]
        public async Task DeleteAsync_RemovesCampeonato()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Campeonato>(context);
            var camp = new Campeonato { Titulo = "Camp1", DataInicio = DateTime.Now, DataFim = DateTime.Now, DataLimiteInscricao = DateTime.Now, Local = "Local", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
            await repo.AddAsync(camp);
            await context.SaveChangesAsync();
            await repo.DeleteAsync(camp.Id);
            await context.SaveChangesAsync();
            Assert.Empty(context.Campeonatos);
        }
    }
}
