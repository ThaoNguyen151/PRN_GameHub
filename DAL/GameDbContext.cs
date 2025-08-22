using System;
using System.Collections.Generic;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public partial class GameDbContext : DbContext
{
    public GameDbContext()
    {
    }

    public GameDbContext(DbContextOptions<GameDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Developer> Developers { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GameCategory> GameCategories { get; set; }

    public virtual DbSet<GameFile> GameFiles { get; set; }

    public virtual DbSet<GameMedium> GameMedia { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<PlayerGame> PlayerGames { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-42T3FDV\\NGUYENTRAN;Database=GameHubProject;User Id=sa;Password=Naa1512004**;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Developer>(entity =>
        {
            entity.HasKey(e => e.DeveloperId).HasName("PK__Develope__DE084CF174CF2096");

            entity.ToTable("Developer");

            entity.HasIndex(e => e.DeveloperName, "UQ__Develope__08E3F54D98A1BE99").IsUnique();

            entity.HasIndex(e => e.UserId, "UQ__Develope__1788CC4D2EE94B83").IsUnique();

            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.DeveloperName).HasMaxLength(200);
            entity.Property(e => e.Website).HasMaxLength(250);

            entity.HasOne(d => d.User).WithOne(p => p.Developer)
                .HasForeignKey<Developer>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Developer__UserI__4222D4EF");
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.GameId).HasName("PK__Game__2AB897FDDC0F6A09");

            entity.ToTable("Game");

            entity.Property(e => e.AgeRating).HasMaxLength(10);
            entity.Property(e => e.CountPlayer).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasDefaultValue("1.0");

            entity.HasOne(d => d.Category).WithMany(p => p.Games)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Game__CategoryId__49C3F6B7");

            entity.HasOne(d => d.Developer).WithMany(p => p.Games)
                .HasForeignKey(d => d.DeveloperId)
                .HasConstraintName("FK__Game__DeveloperI__48CFD27E");
        });

        modelBuilder.Entity<GameCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__GameCate__19093A0BE06F6840");

            entity.ToTable("GameCategory");

            entity.HasIndex(e => e.CategoryName, "UQ__GameCate__8517B2E08BC32A31").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
        });

        modelBuilder.Entity<GameFile>(entity =>
        {
            entity.HasKey(e => e.FileId).HasName("PK__GameFile__6F0F98BF2ADC9E06");

            entity.ToTable("GameFile");

            entity.Property(e => e.DownloadCount).HasDefaultValue(0);
            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.FileUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Platform).HasMaxLength(50);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Game).WithMany(p => p.GameFiles)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("FK__GameFile__GameId__534D60F1");
        });

        modelBuilder.Entity<GameMedium>(entity =>
        {
            entity.HasKey(e => e.MediaId).HasName("PK__GameMedi__B2C2B5CF88A2F00D");

            entity.Property(e => e.CloudinaryPublicId).HasMaxLength(200);
            entity.Property(e => e.MediaType).HasMaxLength(20);
            entity.Property(e => e.MediaUrl).HasMaxLength(500);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Game).WithMany(p => p.GameMedia)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("FK__GameMedia__GameI__4D94879B");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A3823EF8F2D");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TransactionCode).HasMaxLength(200);

            entity.HasOne(d => d.Game).WithMany(p => p.Payments)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__GameId__656C112C");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__Payment__66603565");

            entity.HasOne(d => d.Player).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__PlayerI__6477ECF3");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("PK__PaymentM__DC31C1D3F150AC19");

            entity.ToTable("PaymentMethod");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MethodName).HasMaxLength(50);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.PlayerId).HasName("PK__Player__4A4E74C804A651C5");

            entity.ToTable("Player");

            entity.HasIndex(e => e.UserId, "UQ__Player__1788CC4DAE4E9B1F").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Player__536C85E45700B7D2").IsUnique();

            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.User).WithOne(p => p.Player)
                .HasForeignKey<Player>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Player__UserId__5812160E");
        });

        modelBuilder.Entity<PlayerGame>(entity =>
        {
            entity.HasKey(e => new { e.PlayerId, e.GameId }).HasName("PK__PlayerGa__88E5FDB7654A3F10");

            entity.ToTable("PlayerGame");

            entity.Property(e => e.PurchaseDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Game).WithMany(p => p.PlayerGames)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PlayerGam__GameI__5CD6CB2B");

            entity.HasOne(d => d.Player).WithMany(p => p.PlayerGames)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PlayerGam__Playe__5BE2A6F2");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C8B107DDF");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ__User__A9D10534300045BF").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JoinDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastLoginDate).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.ProfilePictureUrl).HasMaxLength(500);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Player");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
