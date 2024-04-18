using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using GamesApi.Models;

namespace GamesApi.Data;

/// <summary>
/// https://www.databasestar.com/sample-database-video-games/
/// /// </summary>
public partial class VideoGamesContext : DbContext
{
    public VideoGamesContext()
    {
    }

    public VideoGamesContext(DbContextOptions<VideoGamesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GamePlatform> GamePlatforms { get; set; }

    public virtual DbSet<GamePublisher> GamePublishers { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Platform> Platforms { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<RegionSale> RegionSales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_game");

            entity.ToTable("game", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GameName)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("game_name");
            entity.Property(e => e.GenreId).HasColumnName("genre_id");

            entity.HasOne(d => d.Genre).WithMany(p => p.Games)
                .HasForeignKey(d => d.GenreId)
                .HasConstraintName("fk_gm_gen");
        });

        modelBuilder.Entity<GamePlatform>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_gameplatform");

            entity.ToTable("game_platform", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GamePublisherId).HasColumnName("game_publisher_id");
            entity.Property(e => e.PlatformId).HasColumnName("platform_id");
            entity.Property(e => e.ReleaseYear).HasColumnName("release_year");

            entity.HasOne(d => d.GamePublisher).WithMany(p => p.GamePlatforms)
                .HasForeignKey(d => d.GamePublisherId)
                .HasConstraintName("fk_gpl_gp");

            entity.HasOne(d => d.Platform).WithMany(p => p.GamePlatforms)
                .HasForeignKey(d => d.PlatformId)
                .HasConstraintName("fk_gpl_pla");
        });

        modelBuilder.Entity<GamePublisher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_gamepub");

            entity.ToTable("game_publisher", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.PublisherId).HasColumnName("publisher_id");

            entity.HasOne(d => d.Game).WithMany(p => p.GamePublishers)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("fk_gpu_gam");

            entity.HasOne(d => d.Publisher).WithMany(p => p.GamePublishers)
                .HasForeignKey(d => d.PublisherId)
                .HasConstraintName("fk_gpu_pub");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("genre_pkey");

            entity.ToTable("genre", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GenreName)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("genre_name");
        });

        modelBuilder.Entity<Platform>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("platform_pkey");

            entity.ToTable("platform", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PlatformName)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("platform_name");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("publisher_pkey");

            entity.ToTable("publisher", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PublisherName)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("publisher_name");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("region_pkey");

            entity.ToTable("region", "video_games");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RegionName)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("region_name");
        });

        modelBuilder.Entity<RegionSale>(entity =>
        {
            entity.HasKey(e => new {e.RegionId, e.GamePlatformId});
            entity
                // .HasNoKey()
                .ToTable("region_sales", "video_games");

            entity.Property(e => e.GamePlatformId).HasColumnName("game_platform_id");
            entity.Property(e => e.NumSales)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("NULL::numeric")
                .HasColumnName("num_sales");
            entity.Property(e => e.RegionId).HasColumnName("region_id");

            entity.HasOne(d => d.GamePlatform).WithMany()
                .HasForeignKey(d => d.GamePlatformId)
                .HasConstraintName("fk_rs_gp");

            entity.HasOne(d => d.Region).WithMany()
                .HasForeignKey(d => d.RegionId)
                .HasConstraintName("fk_rs_reg");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
