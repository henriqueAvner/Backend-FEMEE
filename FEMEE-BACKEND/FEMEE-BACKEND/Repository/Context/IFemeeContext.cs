using FEMEE_BACKEND.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FEMEE_BACKEND.Repository.Context
{
    public interface IFemeeContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Campeonato> Campeonatos { get; set; }
        public DbSet<Time> Times { get; set; }
        public DbSet<InscricaoCampeonato> InscricoesCampeonato { get; set; }
        public DbSet<Jogador> Jogadores { get; set; }
        public DbSet<Partida> Partidas { get; set; }
        public DbSet<Noticia> Noticias { get; set; }

        public DbSet<Conquista> Conquistas { get; set; }

        public DbSet<Jogo> Jogos { get; set; }


    }
}
