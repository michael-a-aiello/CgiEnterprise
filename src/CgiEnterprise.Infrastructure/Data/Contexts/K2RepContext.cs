using System;
using System.Collections.Generic;
using CgiEnterprise.Infrastructure.Data.Entities.Rep;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Data.Contexts;

public partial class K2RepContext : DbContext
{
    public K2RepContext(DbContextOptions<K2RepContext> options)
        : base(options)
    {
    }

    public virtual DbSet<input_parm> input_parms { get; set; }

    public virtual DbSet<output_parm> output_parms { get; set; }

    public virtual DbSet<report> reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<input_parm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("input_parm", "rep");

            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.parm_datatype)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.parm_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.parm_name)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.report).WithMany()
                .HasForeignKey(d => d.report_id)
                .HasConstraintName("FK__input_par__repor__2B7F66B9");
        });

        modelBuilder.Entity<output_parm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("output_parm", "rep");

            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.parm_datatype)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.parm_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.parm_name)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.report).WithMany()
                .HasForeignKey(d => d.report_id)
                .HasConstraintName("FK__output_pa__repor__2E5BD364");
        });

        modelBuilder.Entity<report>(entity =>
        {
            entity.HasKey(e => e.report_id).HasName("PK__report__779B7C58C5575E66");

            entity.ToTable("report", "rep");

            entity.Property(e => e.report_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.proc_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
