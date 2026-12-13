using CinemaDomain;
using CinemaRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CinemaRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Genero> Genero { get; set; } = null!;
        public DbSet<Filme> Filme { get; set; } = null!;
        public DbSet<Sala> Sala { get; set; } = null!;
        public DbSet<Sessao> Sessao { get; set; } = null!;
        public DbSet<Ingresso> Ingresso { get; set; } = null!;
        public DbSet<IngressoItem> IngressoItem { get; set; } = null!;

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Genero>(new GeneroMap().Configure);
            modelBuilder.Entity<Filme>(new FilmeMap().Configure);
            modelBuilder.Entity<Sala>(new SalaMap().Configure);
            modelBuilder.Entity<Sessao>(new SessaoMap().Configure);
            modelBuilder.Entity<Ingresso>(new IngressoMap().Configure);
            modelBuilder.Entity<IngressoItem>(new IngressoItemMap().Configure);
        }
    }
}
