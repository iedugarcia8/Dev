using AlertasConvenios.Models;
using Microsoft.EntityFrameworkCore;

namespace AlertasConvenios.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Convenio> Convenios => Set<Convenio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Convenio>(entity =>
        {
            entity.Property(c => c.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(c => c.Responsable).HasMaxLength(120).IsRequired();
            entity.Property(c => c.CorreoNotificacion).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Descripcion).HasMaxLength(500);
        });
    }
}
