using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Quan_Ly_Sach.Models;

public partial class db_ad2549_baitapContext : DbContext
{
    public db_ad2549_baitapContext()
    {
    }

    public db_ad2549_baitapContext(DbContextOptions<db_ad2549_baitapContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Loai_Sach> Loai_Saches { get; set; }

    public virtual DbSet<Sach> Saches { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=sql5112.site4now.net;Database=db_ad2549_baitap;User Id = db_ad2549_baitap_admin; Password=Neednottoknow0510@; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loai_Sach>(entity =>
        {
            entity.HasKey(e => e.Ma_Loai);

            entity.ToTable("Loai_Sach");

            entity.Property(e => e.Ma_Loai).ValueGeneratedNever();
            entity.Property(e => e.Ten_Loai).HasMaxLength(50);
        });

        modelBuilder.Entity<Sach>(entity =>
        {
            entity.HasKey(e => e.Ma_Sach);

            entity.ToTable("Sach");

            entity.Property(e => e.Ma_Sach)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ten_Sach).HasMaxLength(200);

            entity.HasOne(d => d.Ma_LoaiNavigation).WithMany(p => p.Saches)
                .HasForeignKey(d => d.Ma_Loai)
                .HasConstraintName("FK_Sach_Loai_Sach");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
