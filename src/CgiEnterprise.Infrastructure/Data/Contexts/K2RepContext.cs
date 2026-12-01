using CgiEnterprise.Infrastructure.Data.Entities.Rep;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Data.Contexts;

public partial class K2RepContext : DbContext
{
    public K2RepContext(DbContextOptions<K2RepContext> options)
        : base(options)
    {
    }

    public virtual DbSet<InputParm> InputParms { get; set; }

    public virtual DbSet<OutputParm> OutputParms { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InputParm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("input_parm", "rep");

            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ParmDatatype)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ParmId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ParmName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Report).WithMany()
                .HasForeignKey(d => d.ReportId)
                .HasConstraintName("FK__input_par__repor__2B7F66B9");
        });

        modelBuilder.Entity<OutputParm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("output_parm", "rep");

            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ParmDatatype)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ParmId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ParmName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Report).WithMany()
                .HasForeignKey(d => d.ReportId)
                .HasConstraintName("FK__output_pa__repor__2E5BD364");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__report__779B7C58C5575E66");

            entity.ToTable("report", "rep");

            entity.Property(e => e.ReportId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProcName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
