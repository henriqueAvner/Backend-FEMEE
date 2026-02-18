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
    public class JogadorRepositoryTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsJogador()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Jogador>(context);
            var jogador = new Jogador { NickName = "Jogador1", UserId = 1, Funcao = FEMEE_BACKEND.Models.Enums.FuncaoJogador.Jogador, Status = FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo };
            await repo.AddAsync(jogador);
            await context.SaveChangesAsync();
            Assert.Single(context.Jogadores);
        }

        [Fact]
        public async Task DeleteAsync_RemovesJogador()
        {
            using var context = GetInMemoryContext();
            var repo = new GenericRepository<Jogador>(context);
            var jogador = new Jogador { NickName = "Jogador1", UserId = 1, Funcao = FEMEE_BACKEND.Models.Enums.FuncaoJogador.Jogador, Status = FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo };
            await repo.AddAsync(jogador);
            await context.SaveChangesAsync();
            await repo.DeleteAsync(jogador.Id);
            await context.SaveChangesAsync();
            Assert.Empty(context.Jogadores);
        }
    }
}
