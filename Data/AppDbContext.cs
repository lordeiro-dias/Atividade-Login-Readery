using System;
using System.Collections.Generic;
using AtividadeLoginReadery.Models;
using Microsoft.EntityFrameworkCore;

namespace AtividadeLoginReadery.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF976F3D2489");

            entity.ToTable("Usuario", tb => tb.HasTrigger("trg_LogUsuario"));
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
