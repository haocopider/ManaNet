using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanSu.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BangLuong> BangLuongs { get; set; }

    public virtual DbSet<ChamCong> ChamCongs { get; set; }

    public virtual DbSet<DuAn> DuAns { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhanVienDuAn> NhanVienDuAns { get; set; }

    public virtual DbSet<PhongBan> PhongBans { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-UM7849T\\SQLEXPRESS;Initial Catalog=ManaNet;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BangLuong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC07321382F1");

            entity.ToTable("BangLuong");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.BangLuongs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__BangLuong__MaNgu__6FE99F9F");
        });

        modelBuilder.Entity<ChamCong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChamCong__3214EC07C7C1A49C");

            entity.ToTable("ChamCong");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.ChamCongs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__ChamCong__MaNguo__440B1D61");
        });

        modelBuilder.Entity<DuAn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DuAn__3214EC071A578382");

            entity.ToTable("DuAn");

            entity.Property(e => e.TenDuAn).HasMaxLength(100);

            entity.HasOne(d => d.MaPhongBanNavigation).WithMany(p => p.DuAns)
                .HasForeignKey(d => d.MaPhongBan)
                .HasConstraintName("FK__DuAn__MaPhongBan__30F848ED");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NguoiDun__3214EC0755B2DD6D");

            entity.ToTable("NguoiDung");

            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HinhAnh).HasMaxLength(255);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaXacNhan).HasMaxLength(6);
            entity.Property(e => e.MatKhau).HasMaxLength(100);
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);

            entity.HasOne(d => d.MaPhongBanNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.MaPhongBan)
                .HasConstraintName("FK__NguoiDung__MaPho__3D5E1FD2");

            entity.HasOne(d => d.VaiTro).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.VaiTroId)
                .HasConstraintName("FK__NguoiDung__VaiTr__3C69FB99");
        });

        modelBuilder.Entity<NhanVienDuAn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhanVien__3214EC071A542399");

            entity.ToTable("NhanVienDuAn");

            entity.Property(e => e.HoaHong).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaDuAnNavigation).WithMany(p => p.NhanVienDuAns)
                .HasForeignKey(d => d.MaDuAn)
                .HasConstraintName("FK__NhanVienD__MaDuA__412EB0B6");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.NhanVienDuAns)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__NhanVienD__MaNgu__403A8C7D");
        });

        modelBuilder.Entity<PhongBan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PhongBan__3214EC075B41B3F6");

            entity.ToTable("PhongBan");

            entity.Property(e => e.TenPhongBan).HasMaxLength(100);
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VaiTro__3214EC07E40FC652");

            entity.ToTable("VaiTro");

            entity.Property(e => e.LuongCoBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenVaiTro).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
