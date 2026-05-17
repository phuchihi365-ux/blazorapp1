using BlazorApp1.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace BlazorApp1.Models;

public partial class Ltcsdl2Context : DbContext
{
    public Ltcsdl2Context()
    {
    }

    public Ltcsdl2Context(DbContextOptions<Ltcsdl2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<SanPham> SanPhams { get; set; }
    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }
    public virtual DbSet<KhachHang> KhachHangs { get; set; }
    public virtual DbSet<HoaDon> HoaDons { get; set; }
    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public virtual DbSet<ChiTietKhachHang> ChiTietKhachHangs { get; set; }

   /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=LTCSDL;Trusted_Connection=True;TrustServerCertificate=True;");
   */
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SanPham>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SanPham");

            entity.Property(e => e.BảoHành)
                .HasMaxLength(255)
                .HasColumnName("Bảo hành");
            entity.Property(e => e.GiáThànhVnđ).HasColumnName("Giá thành (VNĐ)");
            entity.Property(e => e.MãSảnPhẩm)
                .HasMaxLength(255)
                .HasColumnName("Mã sản phẩm");
            entity.Property(e => e.PhânLoại)
                .HasMaxLength(255)
                .HasColumnName("Phân loại");
            entity.Property(e => e.ThôngSốKỹThuật)
                .HasMaxLength(255)
                .HasColumnName("Thông số kỹ thuật");
            entity.Property(e => e.ThươngHiệu)
                .HasMaxLength(255)
                .HasColumnName("Thương hiệu");
            entity.Property(e => e.TênSảnPhẩm)
                .HasMaxLength(255)
                .HasColumnName("Tên sản phẩm");
            entity.Property(e => e.TồnKho).HasColumnName("Tồn kho");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
