using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class NhanVienDuAn
{
    public int Id { get; set; }

    public int? MaNguoiDung { get; set; }

    public int? MaDuAn { get; set; }

    public decimal? HoaHong { get; set; }

    public virtual DuAn? MaDuAnNavigation { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
