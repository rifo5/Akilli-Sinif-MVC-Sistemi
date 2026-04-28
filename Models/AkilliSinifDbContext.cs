using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AkilliSinifWebApp.Models;

public partial class AkilliSinifDbContext : DbContext
{
    public AkilliSinifDbContext()
    {
    }

    public AkilliSinifDbContext(DbContextOptions<AkilliSinifDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alarmlar> Alarmlars { get; set; }

    public virtual DbSet<Olcumler> Olcumlers { get; set; }

    public virtual DbSet<Sensorler> Sensorlers { get; set; }

    public virtual DbSet<Siniflar> Siniflars { get; set; }

    public virtual DbSet<VwSinifOlcumRaporu> VwSinifOlcumRaporus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=AkilliSinifDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alarmlar>(entity =>
        {
            entity.HasKey(e => e.AlarmId).HasName("PK__Alarmlar__43E5EB15743D23B9");

            entity.ToTable("Alarmlar");

            entity.Property(e => e.AlarmId).HasColumnName("AlarmID");
            entity.Property(e => e.AlarmMesaji).HasMaxLength(100);
            entity.Property(e => e.AlarmZamani)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OlcumId).HasColumnName("OlcumID");
        });

        modelBuilder.Entity<Olcumler>(entity =>
        {
            entity.HasKey(e => e.OlcumId).HasName("PK__Olcumler__DFF8496AB43288F0");

            entity.ToTable("Olcumler", tb => tb.HasTrigger("Trg_CO2_Alarmi"));

            entity.Property(e => e.OlcumId).HasColumnName("OlcumID");
            entity.Property(e => e.Co2Degeri).HasColumnName("CO2_Degeri");
            entity.Property(e => e.KayitZamani)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SensorId).HasColumnName("SensorID");
            entity.Property(e => e.Sicaklik).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Sensor).WithMany(p => p.Olcumlers)
                .HasForeignKey(d => d.SensorId)
                .HasConstraintName("FK__Olcumler__Sensor__5070F446");
        });

        modelBuilder.Entity<Sensorler>(entity =>
        {
            entity.HasKey(e => e.SensorId).HasName("PK__Sensorle__D809841ADC23CA64");

            entity.ToTable("Sensorler");

            entity.Property(e => e.SensorId).HasColumnName("SensorID");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("Aktif");
            entity.Property(e => e.SensorTipi).HasMaxLength(50);
            entity.Property(e => e.SinifId).HasColumnName("SinifID");

            entity.HasOne(d => d.Sinif).WithMany(p => p.Sensorlers)
                .HasForeignKey(d => d.SinifId)
                .HasConstraintName("FK__Sensorler__Sinif__4CA06362");
        });

        modelBuilder.Entity<Siniflar>(entity =>
        {
            entity.HasKey(e => e.SinifId).HasName("PK__Siniflar__5D59A8ABF4DD8C15");

            entity.ToTable("Siniflar");

            entity.Property(e => e.SinifId).HasColumnName("SinifID");
            entity.Property(e => e.SinifAdi).HasMaxLength(50);
        });

        modelBuilder.Entity<VwSinifOlcumRaporu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vw_SinifOlcumRaporu");

            entity.Property(e => e.Co2Degeri).HasColumnName("CO2_Degeri");
            entity.Property(e => e.KayitZamani).HasColumnType("datetime");
            entity.Property(e => e.SensorTipi).HasMaxLength(50);
            entity.Property(e => e.Sicaklik).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SinifAdi).HasMaxLength(50);
            entity.Property(e => e.SinifDurumu)
                .HasMaxLength(4)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
