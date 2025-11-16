using GestaoVoluntariado.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoVoluntariado.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ONG> ONGs { get; set; }
        public DbSet<ProgramaVoluntariado> ProgramasVoluntariado { get; set; }
        public DbSet<Inscricao> Inscricoes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuração do relacionamento 1:N entre ONG e ProgramaVoluntariado
            builder.Entity<ProgramaVoluntariado>()
                .HasOne(p => p.ONG)
                .WithMany(o => o.Programas)
                .HasForeignKey(p => p.ONGId);

            // Configuração do relacionamento N:1 entre Inscricao e ProgramaVoluntariado
            builder.Entity<Inscricao>()
                .HasOne(i => i.Programa)
                .WithMany(p => p.Inscricoes)
                .HasForeignKey(i => i.ProgramaId);

            // Configuração do relacionamento N:1 entre Inscricao e Usuario
            builder.Entity<Inscricao>()
                .HasOne(i => i.Usuario)
                .WithMany(u => u.Inscricoes)
                .HasForeignKey(i => i.UsuarioId);
        }
    }
}
