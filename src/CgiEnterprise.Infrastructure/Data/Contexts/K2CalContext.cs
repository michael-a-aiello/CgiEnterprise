using System;
using System.Collections.Generic;
using CgiEnterprise.Infrastructure.Data.Entities.Cal;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Data.Contexts;

public partial class K2CalContext : DbContext
{
    public K2CalContext(DbContextOptions<K2CalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<calendar> calendars { get; set; }

    public virtual DbSet<holiday> holidays { get; set; }

    public virtual DbSet<month> months { get; set; }

    public virtual DbSet<week> weeks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<calendar>(entity =>
        {
            entity.HasKey(e => e.actual_date).HasName("PK__calendar__AFF397CF70951CF0");

            entity.ToTable("calendar", "cal");

            entity.Property(e => e.actual_day)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.actual_month)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.actual_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month_name)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month_shortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_long)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_name)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_shortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.cgi_week)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_week_friendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.city_month)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.city_month_long)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.city_week_friendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.city_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.day_of_week_name)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.day_of_week_shortname)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.holiday_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<holiday>(entity =>
        {
            entity.HasKey(e => e.holiday_date).HasName("PK__holiday__30A67917A736FFF9");

            entity.ToTable("holiday", "cal");

            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<month>(entity =>
        {
            entity.HasKey(e => e.display_name).HasName("PK__month__2C575877573F025B");

            entity.ToTable("month", "cal");

            entity.HasIndex(e => e.start_date, "UQ__month__A6F661307005A9BE").IsUnique();

            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<week>(entity =>
        {
            entity.HasKey(e => e.display_name).HasName("PK__week__2C575877F206C238");

            entity.ToTable("week", "cal");

            entity.HasIndex(e => e.start_date, "UQ__week__A6F66130367E41EA").IsUnique();

            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
