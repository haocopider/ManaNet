using System;
using System.Collections.Generic;

namespace QuanLyNhanSu.Models;

public partial class ChamCong
{
    public int Id { get; set; }

    public int? MaNguoiDung { get; set; }

    public DateOnly? Ngay { get; set; }

    public TimeOnly? GioVao { get; set; }

    public TimeOnly? GioRa { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
