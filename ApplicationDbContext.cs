using Microsoft.EntityFrameworkCore;
using TrabalhoPim4API.Models;

namespace TrabalhoPim4API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Chamado> Chamados { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Anexo> Anexos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar índices
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Chamado>()
                .HasIndex(c => c.IdUsuario);

            modelBuilder.Entity<Chamado>()
                .HasIndex(c => c.Status);

            modelBuilder.Entity<Comentario>()
                .HasIndex(c => c.IdChamado);

            modelBuilder.Entity<Anexo>()
                .HasIndex(a => a.IdChamado);

            // Configurar relacionamentos
            modelBuilder.Entity<Chamado>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Chamados)
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Chamado)
                .WithMany(ch => ch.Comentarios)
                .HasForeignKey(c => c.IdChamado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Anexo>()
                .HasOne(a => a.Chamado)
                .WithMany(c => c.Anexos)
                .HasForeignKey(a => a.IdChamado)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
