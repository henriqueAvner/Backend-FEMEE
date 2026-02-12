using FEMEE_BACKEND.Models.Entities;
using Microsoft.EntityFrameworkCore;


namespace FEMEE_BACKEND.Repository.Context
{
    public class FemeeContext : DbContext, IFemeeContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Campeonato> Campeonatos { get; set; } = null!;
        public DbSet<Time> Times { get; set; } = null!;
        public DbSet<InscricaoCampeonato> InscricoesCampeonato { get; set; } = null!;
        public DbSet<Jogador> Jogadores { get; set; } = null!;
        public DbSet<Partida> Partidas { get; set; } = null!;
        public DbSet<Noticia> Noticias { get; set; } = null!;
        public DbSet<Conquista> Conquistas { get; set; } = null!;
        public DbSet<Jogo> Jogos { get; set; } = null!;

        public FemeeContext(DbContextOptions<FemeeContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = "Server=localhost;Database=FEMEE;User Id=sa;Password=your_password;";
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração de relacionamentos entre as entidades
            // Relacionamento entre Campeonato e Partida (1:N)
            modelBuilder.Entity<Campeonato>()
                .HasMany(p => p.Partidas)
                .WithOne(c => c.Campeonato)
                .HasForeignKey(p => p.CampeonatoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Campeonato e InscricoesCampeonatos (1:N)
            modelBuilder.Entity<Campeonato>()
                .HasMany(i => i.InscricoesCampeonatos)
                .WithOne(c => c.Campeonato)
                .HasForeignKey(i => i.CampeonatoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Campeonato e Conquistas (1:N)
            modelBuilder.Entity<Campeonato>()
                .HasMany(cn => cn.Conquistas)
                .WithOne(c => c.Campeonato)
                .HasForeignKey(cn => cn.CampeonatoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Time e Jogadores (1:N)
            modelBuilder.Entity<Time>()
                .HasMany(j => j.Jogadores)
                .WithOne(t => t.Time)
                .HasForeignKey(j => j.TimeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Time e InscricoesCampeonatos (1:N)
            modelBuilder.Entity<Time>()
                .HasMany(i => i.InscricoesCampeonatos)
                .WithOne(t => t.Time)
                .HasForeignKey(i => i.TimeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Time e Conquistas (1:N)
            modelBuilder.Entity<Time>()
                .HasMany(c => c.Conquistas)
                .WithOne(t => t.Time)
                .HasForeignKey(c => c.TimeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Time e PartidasCasaTeam (1:N)
            modelBuilder.Entity<Time>()
                .HasMany(t => t.PartidasCasaTeam)
                .WithOne(p => p.TimeA)
                .HasForeignKey(p => p.TimeAId)
                .OnDelete(DeleteBehavior.Cascade);

            // Time e PartidasVisitanteTeam (1:N)
            modelBuilder.Entity<Time>()
                .HasMany(t => t.PartidasVisitanteTeam)
                .WithOne(p => p.TimeB)
                .HasForeignKey(p => p.TimeBId)
                .OnDelete(DeleteBehavior.Cascade);

            // Jogo e Campeonatos (1:N)
            modelBuilder.Entity<Jogo>()
                .HasMany(j => j.Campeonatos)
                .WithOne(c => c.Jogo)
                .HasForeignKey(c => c.JogoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Jogador e User (1:1)
            modelBuilder.Entity<Jogador>()
                .HasOne(j => j.User)
                .WithMany()
                .HasForeignKey(j => j.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Conquista e Time (N:1)
            modelBuilder.Entity<Conquista>()
                .HasOne(c => c.Time)
                .WithMany(t => t.Conquistas)
                .HasForeignKey(c => c.TimeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Conquista e Campeonato (N:1)
            modelBuilder.Entity<Conquista>()
                .HasOne(c => c.Campeonato)
                .WithMany(ca => ca.Conquistas)
                .HasForeignKey(c => c.CampeonatoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Partida e TimeVencedor (N:1)
            modelBuilder.Entity<Partida>()
                .HasOne<Time>()
                .WithMany()
                .HasForeignKey(p => p.TimeVencedorId)
                .OnDelete(DeleteBehavior.SetNull);

            // InscricaoCampeonato e Capitao/User (N:1)
            modelBuilder.Entity<InscricaoCampeonato>()
                .HasOne<Jogador>()
                .WithMany()
                .HasForeignKey(i => i.CapitaoId)
                .OnDelete(DeleteBehavior.SetNull);

            // Noticia e User (Autor) (N:1)
            modelBuilder.Entity<Noticia>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.AutorId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
