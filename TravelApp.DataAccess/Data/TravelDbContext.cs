using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.DataModels;

namespace TravelApp.DataAccess.Data;

public partial class TravelDbContext : DbContext
{
    public TravelDbContext(DbContextOptions<TravelDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Continent> Continents { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    public virtual DbSet<VwDestinationStat> VwDestinationStats { get; set; }

    public virtual DbSet<VwTripOverview> VwTripOverviews { get; set; }

    public virtual DbSet<VwUserProfile> VwUserProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("City");

            entity.Property(e => e.CountryId).HasColumnName("Country_Id");
            entity.Property(e => e.Name).HasMaxLength(64);
            entity.Property(e => e.ExternalCityId);

            entity.HasOne(d => d.Country).WithMany(p => p.Cities)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_City_Country_CountryId");

            entity.HasMany(d => d.Trips).WithMany(p => p.Cities)
                .UsingEntity<Dictionary<string, object>>(
                    "TripStop",
                    r => r.HasOne<Trip>().WithMany()
                        .HasForeignKey("TripId")
                        .HasConstraintName("FK_TripStop_Trip_TripId"),
                    l => l.HasOne<City>().WithMany()
                        .HasForeignKey("CityId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TripStop_City_CityId"),
                    j =>
                    {
                        j.HasKey("CityId", "TripId");
                        j.ToTable("TripStop");
                        j.HasIndex(new[] { "TripId", "CityId" }, "IX_TripStop_TripId");
                        j.IndexerProperty<int>("CityId").HasColumnName("City_Id");
                        j.IndexerProperty<int>("TripId").HasColumnName("Trip_Id");
                    });
        });

        modelBuilder.Entity<Continent>(entity =>
        {
            entity.ToTable("Continent");

            entity.Property(e => e.Name).HasMaxLength(64);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Country");

            entity.Property(e => e.ContinentId).HasColumnName("Continent_Id");
            entity.Property(e => e.Name).HasMaxLength(64);
            entity.Property(e => e.Alpha2Code).HasMaxLength(2).IsUnicode(false).IsFixedLength();

            entity.HasOne(d => d.Continent).WithMany(p => p.Countries)
                .HasForeignKey(d => d.ContinentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Country_Continent_ContinentId");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("Review");

            entity.HasIndex(e => e.TripId, "IX_Review_TripId");

            entity.Property(e => e.Content).HasMaxLength(1024);
            entity.Property(e => e.TripId).HasColumnName("Trip_Id");
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.Trip).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.TripId)
                .HasConstraintName("FK_Review_Trip_TripId");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_User_UserId");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.ToTable("Trip");

            entity.Property(e => e.ExperienceNotes).HasMaxLength(1024);
            entity.Property(e => e.PlanNotes).HasMaxLength(1024);
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.User).WithMany(p => p.Trips)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trip_User_UserId");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.CityId).HasColumnName("City_Id");
            entity.Property(e => e.FirstName).HasMaxLength(128);
            entity.Property(e => e.LastName).HasMaxLength(128);

            entity.HasOne(d => d.City).WithMany(p => p.Users)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_City_CityId");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("UserAccount");

            entity.HasIndex(e => e.NormalizedUserName, "UQ_UserAccount_NormalizedUserName").IsUnique();

            entity.Property(e => e.NormalizedUserName).HasMaxLength(128);
            entity.Property(e => e.PasswordHash).HasMaxLength(512);
            entity.Property(e => e.TravelUserId).HasColumnName("TravelUser_Id");
            entity.Property(e => e.UserName).HasMaxLength(128);

            entity.HasOne(d => d.TravelUser)
                .WithMany(p => p.UserAccounts)
                .HasForeignKey(d => d.TravelUserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserAccount_User_TravelUserId");
        });

        modelBuilder.Entity<VwDestinationStat>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DestinationStats");

            entity.Property(e => e.AvgStars).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.City).HasMaxLength(64);
            entity.Property(e => e.Continent).HasMaxLength(64);
            entity.Property(e => e.Country).HasMaxLength(64);
        });

        modelBuilder.Entity<VwTripOverview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_TripOverview");

            entity.Property(e => e.AvgStars).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.TripStatus).HasMaxLength(10);
        });

        modelBuilder.Entity<VwUserProfile>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_UserProfile");

            entity.Property(e => e.FullName).HasMaxLength(257);
            entity.Property(e => e.HomeCity).HasMaxLength(64);
            entity.Property(e => e.HomeCountry).HasMaxLength(64);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
