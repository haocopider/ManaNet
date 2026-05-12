using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class NguoiDung
{
    public int Id { get; set; }

    public string? HoTen { get; set; }

    public string? MatKhau { get; set; }

    public string? Email { get; set; }

    public string? GioiTinh { get; set; }

    public DateTime? NgaySinh { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public int? VaiTroId { get; set; }

    public int? MaPhongBan { get; set; }

    public string? MaXacNhan { get; set; }

    public string? HinhAnh { get; set; }

    public virtual ICollection<BangLuong> BangLuongs { get; set; } = new List<BangLuong>();

    public virtual ICollection<ChamCong> ChamCongs { get; set; } = new List<ChamCong>();

    public virtual PhongBan? MaPhongBanNavigation { get; set; }

    public virtual ICollection<NhanVienDuAn> NhanVienDuAns { get; set; } = new List<NhanVienDuAn>();

    public virtual VaiTro? VaiTro { get; set; }
}
