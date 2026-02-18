using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Xunit;

namespace FEMEE_BACKEND.Test.Db
{
    public class CampeonatoDbContextTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public void CanQueryCampeonato()
        {
            using var context = GetInMemoryContext();
            context.Campeonatos.Add(new Campeonato { Titulo = "Camp1", DataInicio = DateTime.Now, DataFim = DateTime.Now, DataLimiteInscricao = DateTime.Now, Local = "Local", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now });
            context.SaveChanges();
            var camp = context.Campeonatos.FirstOrDefault(c => c.Titulo == "Camp1");
            Assert.NotNull(camp);
        }
    }
}
