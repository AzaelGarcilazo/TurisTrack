using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace back_end.Models;

public partial class TurismoDbContext : DbContext
{
    public TurismoDbContext()
    {
    }

    public TurismoDbContext(DbContextOptions<TurismoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<LugarTuristico> Lugaresturisticos { get; set; }

    public virtual DbSet<Opinion> Opiniones { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<Visita> Visita { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Idcategoria).HasName("categorias_pkey");

            entity.ToTable("categorias");

            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<LugarTuristico>(entity =>
        {
            entity.HasKey(e => e.Idlugar).HasName("lugaresturisticos_pkey");

            entity.ToTable("lugaresturisticos");

            entity.Property(e => e.Idlugar).HasColumnName("idlugar");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .HasColumnName("direccion");
            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity.Property(e => e.Imagen)
                .HasMaxLength(200)
                .HasColumnName("imagen");
            entity.Property(e => e.Latitud)
                .HasPrecision(10, 6)
                .HasColumnName("latitud");
            entity.Property(e => e.Longitud)
                .HasPrecision(10, 6)
                .HasColumnName("longitud");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
            entity.Property(e => e.Precioentrada)
                .HasPrecision(10, 2)
                .HasColumnName("precioentrada");

            entity.HasOne(d => d.IdcategoriaNavigation).WithMany(p => p.Lugaresturisticos)
                .HasForeignKey(d => d.Idcategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_lugares_categorias");
        });

        modelBuilder.Entity<Opinion>(entity =>
        {
            entity.HasKey(e => e.Idopinion).HasName("opiniones_pkey");

            entity.ToTable("opiniones");

            entity.Property(e => e.Idopinion).HasColumnName("idopinion");
            entity.Property(e => e.Comentario)
                .HasMaxLength(500)
                .HasColumnName("comentario");
            entity.Property(e => e.Fechaopinion)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechaopinion");
            entity.Property(e => e.Idlugar).HasColumnName("idlugar");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Valoracion).HasColumnName("valoracion");

            entity.HasOne(d => d.IdlugarNavigation).WithMany(p => p.Opiniones)
                .HasForeignKey(d => d.Idlugar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_opiniones_lugares");

            entity.HasOne(d => d.IdusuarioNavigation).WithMany(p => p.Opiniones)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_opiniones_usuarios");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Idusuario).HasName("usuarios_pkey");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Email, "usuarios_email_key").IsUnique();

            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Visita>(entity =>
        {
            entity.HasKey(e => e.Idvisita).HasName("visitas_pkey");

            entity.ToTable("visitas");

            entity.Property(e => e.Idvisita).HasColumnName("idvisita");
            entity.Property(e => e.Cantidadvisitantes).HasColumnName("cantidadvisitantes");
            entity.Property(e => e.Fechavisita).HasColumnName("fechavisita");
            entity.Property(e => e.Idlugar).HasColumnName("idlugar");

            entity.HasOne(d => d.IdlugarNavigation).WithMany(p => p.Visita)
                .HasForeignKey(d => d.Idlugar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_visitas_lugares");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
