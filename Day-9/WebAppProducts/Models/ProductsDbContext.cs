using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebAppProducts.Models;

public partial class ProductsDbContext : DbContext
{
    public ProductsDbContext()
    {
    }

    public ProductsDbContext(DbContextOptions<ProductsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server = ASCINLAP61596\\SQLEXPRESS; Database = ProductsDb; Trusted_Connection = True; TrustServerCertificate = True; ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CatId).HasName("PK__Category__6A1C8AFA8B4B2566");

            entity.ToTable("Category");

            entity.HasIndex(e => e.CatName, "UQ__Category__9C61AB261FD7E0E0").IsUnique();

            entity.Property(e => e.CatId).ValueGeneratedNever();
            entity.Property(e => e.CatName).HasMaxLength(50);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Pid).HasName("PK__Product__C577554071A850D8");

            entity.ToTable("Product");

            entity.Property(e => e.Pid)
                .ValueGeneratedNever()
                .HasColumnName("PId");
            entity.Property(e => e.Pcategory).HasColumnName("PCategory");
            entity.Property(e => e.Pname)
                .HasMaxLength(50)
                .HasColumnName("PName");
            entity.Property(e => e.Pprice).HasColumnName("PPrice");

            entity.HasOne(d => d.PcategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Pcategory)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Product__PCatego__4F7CD00D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
