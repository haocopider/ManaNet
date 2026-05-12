using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class PhongBan
{
    public int Id { get; set; }

    public string? TenPhongBan { get; set; }

    public virtual ICollection<DuAn> DuAns { get; set; } = new List<DuAn>();

    public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
}
