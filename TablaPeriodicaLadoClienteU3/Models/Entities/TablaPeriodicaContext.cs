using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace TablaPeriodicaLadoClienteU3.Models.Entities;

public partial class TablaPeriodicaContext : DbContext
{
    public TablaPeriodicaContext()
    {
    }

    public TablaPeriodicaContext(DbContextOptions<TablaPeriodicaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorias> Categorias { get; set; }

    public virtual DbSet<Elementos> Elementos { get; set; }

    public virtual DbSet<Subcategorias> Subcategorias { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("user=root;password=root;server=localhost;database=tabla_periodica", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.36-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Categorias>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PRIMARY");

            entity.ToTable("categorias");

            entity.HasIndex(e => e.Nombre, "nombre").IsUnique();

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.ColorHex)
                .HasMaxLength(7)
                .HasColumnName("color_hex");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Elementos>(entity =>
        {
            entity.HasKey(e => e.NumeroAtomico).HasName("PRIMARY");

            entity.ToTable("elementos");

            entity.HasIndex(e => e.IdCategoria, "idx_categoria");

            entity.HasIndex(e => new { e.Grupo, e.Periodo }, "idx_grupo_periodo");

            entity.HasIndex(e => e.IdSubcategoria, "idx_subcategoria");

            entity.HasIndex(e => e.Nombre, "nombre").IsUnique();

            entity.HasIndex(e => e.Simbolo, "simbolo").IsUnique();

            entity.Property(e => e.NumeroAtomico)
                .ValueGeneratedNever()
                .HasColumnName("numero_atomico");
            entity.Property(e => e.AfinidadElectronica)
                .HasPrecision(10, 2)
                .HasColumnName("afinidad_electronica");
            entity.Property(e => e.ConfiguracionElectronica)
                .HasMaxLength(100)
                .HasColumnName("configuracion_electronica");
            entity.Property(e => e.Densidad)
                .HasPrecision(10, 4)
                .HasColumnName("densidad");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Descubridor)
                .HasMaxLength(100)
                .HasColumnName("descubridor");
            entity.Property(e => e.Electronegatividad)
                .HasPrecision(3, 2)
                .HasColumnName("electronegatividad");
            entity.Property(e => e.EnergiaIonizacion)
                .HasPrecision(10, 2)
                .HasColumnName("energia_ionizacion");
            entity.Property(e => e.EstadoFase)
                .HasColumnType("enum('sólido','líquido','gaseoso','desconocido')")
                .HasColumnName("estado_fase");
            entity.Property(e => e.EstadosOxidacion)
                .HasMaxLength(50)
                .HasColumnName("estados_oxidacion");
            entity.Property(e => e.FechaDescubrimiento)
                .HasMaxLength(50)
                .HasColumnName("fecha_descubrimiento");
            entity.Property(e => e.Grupo).HasColumnName("grupo");
            entity.Property(e => e.Historia)
                .HasColumnType("text")
                .HasColumnName("historia");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.IdSubcategoria).HasColumnName("id_subcategoria");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Periodo).HasColumnName("periodo");
            entity.Property(e => e.PesoAtomico)
                .HasPrecision(10, 4)
                .HasColumnName("peso_atomico");
            entity.Property(e => e.PuntoEbullicion)
                .HasPrecision(10, 2)
                .HasColumnName("punto_ebullicion");
            entity.Property(e => e.PuntoFusion)
                .HasPrecision(10, 2)
                .HasColumnName("punto_fusion");
            entity.Property(e => e.RadioAtomico).HasColumnName("radio_atomico");
            entity.Property(e => e.Simbolo)
                .HasMaxLength(3)
                .HasColumnName("simbolo");
            entity.Property(e => e.UsosAplicaciones)
                .HasColumnType("text")
                .HasColumnName("usos_aplicaciones");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Elementos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("elementos_ibfk_1");

            entity.HasOne(d => d.IdSubcategoriaNavigation).WithMany(p => p.Elementos)
                .HasForeignKey(d => d.IdSubcategoria)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("elementos_ibfk_2");
        });

        modelBuilder.Entity<Subcategorias>(entity =>
        {
            entity.HasKey(e => e.IdSubcategoria).HasName("PRIMARY");

            entity.ToTable("subcategorias");

            entity.HasIndex(e => e.IdCategoria, "id_categoria");

            entity.HasIndex(e => e.Nombre, "nombre").IsUnique();

            entity.Property(e => e.IdSubcategoria).HasColumnName("id_subcategoria");
            entity.Property(e => e.ColorHex)
                .HasMaxLength(7)
                .HasColumnName("color_hex");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Subcategorias)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("subcategorias_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
