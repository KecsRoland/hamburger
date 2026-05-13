using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace hamburger.Models;

public partial class BamburgershopContext : DbContext
{
    public BamburgershopContext()
    {
    }

    public BamburgershopContext(DbContextOptions<BamburgershopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Hamburger> Hamburgers { get; set; }

    public virtual DbSet<Herkentyuburger> Herkentyuburgers { get; set; }

    public virtual DbSet<Jogok> Jogoks { get; set; }

    public virtual DbSet<Osszetevok> Osszetevoks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("SERVER=localhost;PORT=3306;DATABASE=bamburgershop;USER=root;PASSWORD=;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hamburger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hamburger");

            entity.HasIndex(e => e.Nev, "Nev").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.HusegPont).HasColumnType("int(11)");
            entity.Property(e => e.Nev).HasColumnType("text");
        });

        modelBuilder.Entity<Herkentyuburger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("herkentyuburger");

            entity.HasIndex(e => e.HamburgerId, "HamburgerId");

            entity.HasIndex(e => e.OsszetevoId, "OsszetevoId");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.HamburgerId).HasColumnType("int(11)");
            entity.Property(e => e.MennyisegiEgyseg).HasMaxLength(16);
            entity.Property(e => e.OsszetevoId).HasColumnType("int(11)");

            entity.HasOne(d => d.Hamburger).WithMany(p => p.Herkentyuburgers)
                .HasForeignKey(d => d.HamburgerId)
                .HasConstraintName("herkentyuburger_ibfk_2");

            entity.HasOne(d => d.Osszetevo).WithMany(p => p.Herkentyuburgers)
                .HasForeignKey(d => d.OsszetevoId)
                .HasConstraintName("herkentyuburger_ibfk_1");
        });

        modelBuilder.Entity<Jogok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("jogok");

            entity.HasIndex(e => e.Szint, "Szint").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Leiras).HasMaxLength(100);
            entity.Property(e => e.Nev).HasMaxLength(64);
            entity.Property(e => e.Szint).HasColumnType("int(1)");
        });

        modelBuilder.Entity<Osszetevok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("osszetevok");

            entity.HasIndex(e => e.Nev, "Nev").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Nev).HasMaxLength(64);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.HasIndex(e => e.Email, "Email_2");

            entity.HasIndex(e => e.FelhasznaloNev, "FelhasznaloNev").IsUnique();

            entity.HasIndex(e => e.Jogosultsag, "Jogosultsag");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Aktiv).HasColumnType("int(1)");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FelhasznaloNev).HasMaxLength(100);
            entity.Property(e => e.Hash)
                .HasMaxLength(64)
                .HasColumnName("HASH");
            entity.Property(e => e.Jogosultsag).HasColumnType("int(1)");
            entity.Property(e => e.ProfilKepUtvonal).HasMaxLength(64);
            entity.Property(e => e.RegisztracioDatuma)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime");
            entity.Property(e => e.Salt)
                .HasMaxLength(64)
                .HasColumnName("SALT");
            entity.Property(e => e.TeljesNev).HasMaxLength(60);

            entity.HasOne(d => d.JogosultsagNavigation).WithMany(p => p.Users)
                .HasPrincipalKey(p => p.Szint)
                .HasForeignKey(d => d.Jogosultsag)
                .HasConstraintName("user_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
