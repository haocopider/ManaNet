using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class VaiTro
{
    public int Id { get; set; }

    public string? TenVaiTro { get; set; }

    public decimal? LuongCoBan { get; set; }

    public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
}
