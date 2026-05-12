using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using QuanLyNhanSu.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanSu.Services
{
    public class BangLuongService
    {
        private readonly AppDbContext _context;

        public BangLuongService(AppDbContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ bảng lương (bao gồm thông tin người dùng)
        public List<BangLuong> GetAll()
        {
            return _context.BangLuongs
                .Include(b => b.MaNguoiDungNavigation)
                .ThenInclude(u => u.MaPhongBanNavigation)
                .Include(b => b.MaNguoiDungNavigation)
                .ThenInclude(nd => nd.VaiTro)
                .ToList();
        }

        // Lấy bảng lương theo ID
        public List<BangLuong> GetById(int id)
        {
            return _context.BangLuongs
                .Where(b => b.MaNguoiDung == id)
                .ToList();
        }

        // Thêm bảng lương mới
        public void Add(BangLuong bangLuong)
        {
            _context.BangLuongs.Add(bangLuong);
            _context.SaveChanges();
        }

        // Cập nhật bảng lương
        public void Update(BangLuong bangLuong)
        {
            var existing = _context.BangLuongs.FirstOrDefault(b => b.Id == bangLuong.Id);
            if (existing == null) return;

            // Tính lương theo giờ
            float luongTheoGio = (float)(bangLuong.Luong / 144);

            // Tổng lương = lương cơ bản + thưởng + tiền giờ làm thêm
            double tongLuong = (double)((double)bangLuong.Luong + (double)bangLuong.Thuong + (luongTheoGio * (bangLuong.SoGioLam - 144) * 2));

            // Cập nhật thông tin
            existing.MaNguoiDung = bangLuong.MaNguoiDung;
            existing.Thang = bangLuong.Thang;
            existing.Nam = bangLuong.Nam;
            existing.SoGioLam = bangLuong.SoGioLam;
            existing.Luong = bangLuong.Luong;
            existing.Thuong = bangLuong.Thuong;
            existing.TongLuong = tongLuong;

            _context.SaveChanges();
        }

        // Xóa bảng lương
        public void Delete(int id)
        {
            var bangLuong = _context.BangLuongs.Find(id);
            if (bangLuong != null)
            {
                _context.BangLuongs.Remove(bangLuong);
                _context.SaveChanges();
            }
        }

        public List<BangLuong> GetBangLuongByMonthAndYear(int month, int year)
        {
            return _context.BangLuongs
                .Include(b => b.MaNguoiDungNavigation)
                .Where(b => b.Thang == month && b.Nam == year)
                .ToList();
        }

        // Lấy bảng lương của 1 người dùng theo tháng-năm
        public BangLuong? GetByUserMonthYear(int maNguoiDung, int thang, int nam)
        {
            return _context.BangLuongs
                .FirstOrDefault(b => b.MaNguoiDung == maNguoiDung && b.Thang == thang && b.Nam == nam);
        }
    }
}
