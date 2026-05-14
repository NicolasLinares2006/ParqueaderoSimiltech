using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Parqueadero.Infrastructure.Models;

namespace Parqueadero.Infrastructure.Data;

public partial class ParqueaderoContext : DbContext
{
    public ParqueaderoContext()
    {
    }

    public ParqueaderoContext(DbContextOptions<ParqueaderoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LogsCorreo> LogsCorreos { get; set; }

    public virtual DbSet<Tarifa> Tarifas { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogsCorreo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogsCorr__3214EC0731E131C1");

            entity.ToTable("LogsCorreo");

            entity.HasIndex(e => new { e.VehiculoId, e.FechaEnvio }, "idx_vehiculo_fecha");

            entity.Property(e => e.Asunto)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Destinatario)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.FechaEnvio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Vehiculo).WithMany(p => p.LogsCorreos)
                .HasForeignKey(d => d.VehiculoId)
                .HasConstraintName("fk_vehiculo_log");
        });

        modelBuilder.Entity<Tarifa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tarifas__3214EC0711FDF4AC");

            entity.HasIndex(e => new { e.TipoVehiculo, e.FechaVigencia }, "uk_tipo_fecha").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TarifaPorMinuto).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TipoVehiculo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Vehiculo__3214EC07139BEB92");

            entity.HasIndex(e => e.Placa, "UQ__Vehiculo__8310F99D7B7C971D").IsUnique();

            entity.HasIndex(e => e.FechaIngreso, "idx_fechaIngreso");

            entity.HasIndex(e => new { e.Placa, e.Estado }, "idx_placa_estado");

            entity.Property(e => e.CorreoEnviado).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("Activo");
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaSalida).HasColumnType("datetime");
            entity.Property(e => e.Placa)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoVehiculo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ValorPagado).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
