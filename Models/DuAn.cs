using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class DuAn
{
    public int Id { get; set; }

    public string? TenDuAn { get; set; }

    public string? MoTa { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public int? MaPhongBan { get; set; }

    public virtual PhongBan? MaPhongBanNavigation { get; set; }

    public virtual ICollection<NhanVienDuAn> NhanVienDuAns { get; set; } = new List<NhanVienDuAn>();
}
