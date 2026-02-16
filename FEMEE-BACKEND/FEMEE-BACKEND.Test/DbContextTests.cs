using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System;
using System.Linq;

namespace FEMEE_BACKEND.Test
{
    public class DbContextTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public void CanInsertUserIntoDatabase()
        {
            using var context = GetInMemoryContext();
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            context.Users.Add(user);
            context.SaveChanges();
            Assert.Equal(1, context.Users.Count());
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

        [Fact]
        public void CanUpdateUser()
        {
            using var context = GetInMemoryContext();
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            context.Users.Add(user);
            context.SaveChanges();
            user.Nome = "NovoNome";
            context.Users.Update(user);
            context.SaveChanges();
            Assert.Equal("NovoNome", context.Users.First().Nome);
        }

        [Fact]
        public void CanDeleteUser()
        {
            using var context = GetInMemoryContext();
            var user = new User { Nome = "Teste", Email = "teste@email.com", Senha = "123", Telefone = "123456789", DataCriacao = DateTime.Now, DataAtualizacao = DateTime.Now };
            context.Users.Add(user);
            context.SaveChanges();
            context.Users.Remove(user);
            context.SaveChanges();
            Assert.Empty(context.Users);
        }
    }
}
