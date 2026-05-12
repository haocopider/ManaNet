using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class BangLuong
{
    public int Id { get; set; }

    public int? MaNguoiDung { get; set; }

    public int? Thang { get; set; }

    public int? Nam { get; set; }

    public int? SoGioLam { get; set; }

    public double? Thuong { get; set; }

    public double? Luong { get; set; }

    public double? TongLuong { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
