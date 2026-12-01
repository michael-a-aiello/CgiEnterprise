using CgiEnterprise.Infrastructure.Data.Entities.Cal;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Data.Contexts;

public partial class K2CalContext : DbContext
{
    public K2CalContext(DbContextOptions<K2CalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Calendar> Calendars { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Month> Months { get; set; }

    public virtual DbSet<Week> Weeks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Calendar>(entity =>
        {
            entity.HasKey(e => e.ActualDate).HasName("PK__calendar__AFF397CF70951CF0");

            entity.ToTable("calendar", "cal");

            entity.Property(e => e.ActualDay)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ActualMonth)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ActualYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonth)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonthName)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonthShortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonth)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthLong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthName)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthShortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CgiWeek)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiWeekFriendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CityMonth)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.CityMonthLong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CityWeekFriendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CityYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.DayOfWeekName)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.DayOfWeekShortname)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.HolidayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.HolidayDate).HasName("PK__holiday__30A67917A736FFF9");

            entity.ToTable("holiday", "cal");

            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Month>(entity =>
        {
            entity.HasKey(e => e.DisplayName).HasName("PK__month__2C575877573F025B");

            entity.ToTable("month", "cal");

            entity.HasIndex(e => e.StartDate, "UQ__month__A6F661307005A9BE").IsUnique();

            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Week>(entity =>
        {
            entity.HasKey(e => e.DisplayName).HasName("PK__week__2C575877F206C238");

            entity.ToTable("week", "cal");

            entity.HasIndex(e => e.StartDate, "UQ__week__A6F66130367E41EA").IsUnique();

            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
