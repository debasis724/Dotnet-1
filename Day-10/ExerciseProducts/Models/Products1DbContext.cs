using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ExerciseProducts.Models;

public partial class Products1DbContext : DbContext
{
    public Products1DbContext()
    {
    }

    public Products1DbContext(DbContextOptions<Products1DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CompanyInfo> CompanyInfos { get; set; }

    public virtual DbSet<ProductInfo> ProductInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server = ASCINLAP61596\\SQLEXPRESS; Database = Products1Db; Trusted_Connection = True; TrustServerCertificate = True; ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CompanyI__3214EC0771A596F0");

            entity.ToTable("CompanyInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Cname)
                .HasMaxLength(50)
                .HasColumnName("CName");
        });

        modelBuilder.Entity<ProductInfo>(entity =>
        {
            entity.HasKey(e => e.Pid).HasName("PK__ProductI__C5775540E21D4CC1");

            entity.ToTable("ProductInfo");

            entity.Property(e => e.Pid).HasColumnName("PId");
            entity.Property(e => e.Pmdate).HasColumnName("PMDate");
            entity.Property(e => e.Pname)
                .HasMaxLength(50)
                .HasColumnName("PName");
            entity.Property(e => e.Pprice).HasColumnName("PPrice");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.ProductInfos)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__ProductInfo__Id__4BAC3F29");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
