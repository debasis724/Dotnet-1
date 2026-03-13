using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ExerciseDbFirst.Models;

public partial class StudentsFeeDbContext : DbContext
{
    public StudentsFeeDbContext()
    {
    }

    public StudentsFeeDbContext(DbContextOptions<StudentsFeeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Fee> Fees { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server = ASCINLAP61596\\SQLEXPRESS; Database = StudentsFeeDb; Trusted_Connection = True; TrustServerCertificate = True; ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fee>(entity =>
        {
            entity.HasKey(e => e.Tid).HasName("PK__Fee__C451DB316D89F501");

            entity.ToTable("Fee");

            entity.Property(e => e.Sfee).HasColumnName("SFee");
            entity.Property(e => e.Sid).HasColumnName("SId");

            entity.HasOne(d => d.SidNavigation).WithMany(p => p.Fees)
                .HasForeignKey(d => d.Sid)
                .HasConstraintName("FK__Fee__SId__4D94879B");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PK__Student__CA195950A2F2A26F");

            entity.ToTable("Student");

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SId");
            entity.Property(e => e.Scontact)
                .HasMaxLength(50)
                .HasColumnName("SContact");
            entity.Property(e => e.Semail)
                .HasMaxLength(50)
                .HasColumnName("SEmail");
            entity.Property(e => e.Sname)
                .HasMaxLength(50)
                .HasColumnName("SName");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
