using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Xunit;

namespace FEMEE_BACKEND.Test.Db
{
    public class JogadorDbContextTests
    {
        private FemeeContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<FemeeContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FemeeContext(options);
        }

        [Fact]
        public void CanInsertJogadorIntoDatabase()
        {
            using var context = GetInMemoryContext();
            var jogador = new Jogador { NickName = "Jogador1", UserId = 1, Funcao = FEMEE_BACKEND.Models.Enums.FuncaoJogador.Jogador, Status = FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo };
            context.Jogadores.Add(jogador);
            context.SaveChanges();
            Assert.Single(context.Jogadores);
        }

        [Fact]
        public void CanDeleteJogador()
        {
            using var context = GetInMemoryContext();
            var jogador = new Jogador { NickName = "Jogador1", UserId = 1, Funcao = FEMEE_BACKEND.Models.Enums.FuncaoJogador.Jogador, Status = FEMEE_BACKEND.Models.Enums.StatusJogador.Ativo };
            context.Jogadores.Add(jogador);
            context.SaveChanges();
            context.Jogadores.Remove(jogador);
            context.SaveChanges();
            Assert.Empty(context.Jogadores);
        }
    }
}
