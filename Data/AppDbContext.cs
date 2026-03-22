using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ReserveSpaces.Models;

namespace ReserveSpaces.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ManageReserf> ManageReserves { get; set; }

    public virtual DbSet<Reserf> Reserves { get; set; }

    public virtual DbSet<ReserveStatus> ReserveStatuses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Space> Spaces { get; set; }

    public virtual DbSet<SpaceStatus> SpaceStatuses { get; set; }

    public virtual DbSet<SpaceType> SpaceTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ManageReserf>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ManageReserve");

            entity.Property(e => e.ManagedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.ManagedByNavigation).WithMany(p => p.ManageReserves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Manage_Admin");

            entity.HasOne(d => d.Reserve).WithOne(p => p.ManageReserf)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Manage_Reserve");

            entity.HasOne(d => d.ReserveStatus).WithMany(p => p.ManageReserves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Manage_Status");
        });

        modelBuilder.Entity<Reserf>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Reserve");

            entity.HasIndex(e => new { e.SpaceId, e.ReserveDate, e.ReserveTimeStart }, "UQ_NoOverlappingReserves")
                .IsUnique()
                .HasFilter("([reserveStatusId]=(2))");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(CONVERT([date],getutcdate()))");

            entity.HasOne(d => d.ReserveStatus).WithMany(p => p.Reserves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserve_Status");

            entity.HasOne(d => d.SolicitedByNavigation).WithMany(p => p.Reserves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserve_User");

            entity.HasOne(d => d.Space).WithMany(p => p.Reserves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reserve_Space");
        });

        modelBuilder.Entity<ReserveStatus>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Rol");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Space>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Space");

            entity.HasOne(d => d.SpaceStatus).WithMany(p => p.Spaces)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Space_Status");

            entity.HasOne(d => d.SpaceType).WithMany(p => p.Spaces)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Space_Type");
        });

        modelBuilder.Entity<SpaceStatus>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<SpaceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SpaceType");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_User");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Rol).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
