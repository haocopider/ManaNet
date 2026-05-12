using Microsoft.EntityFrameworkCore;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.Services
{

    public class NguoiDungService 
    {
        private readonly AppDbContext _context;

        public NguoiDungService(AppDbContext context)
        {
            _context = context;
        }

        public void Add(NguoiDung entity)
        {
            _context.NguoiDungs.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = _context.NguoiDungs.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                // Xóa tất cả bản ghi lương liên quan
                var luongs = _context.BangLuongs.Where(b => b.MaNguoiDung == id);
                _context.BangLuongs.RemoveRange(luongs);

                // Xóa người dùng
                _context.NguoiDungs.Remove(user);

                _context.SaveChanges();
            }
        }


        public List<NguoiDung> GetAll()
        {
            return  _context.NguoiDungs
                          .Include(n => n.MaPhongBanNavigation)
                          .Include(n => n.VaiTro)
                          .Include(n => n.NhanVienDuAns)
                              .ThenInclude(nd => nd.MaDuAnNavigation).ToList();
        }

        public NguoiDung? GetById(int id)
        {
            return _context.NguoiDungs
                .Include(n => n.MaPhongBanNavigation)
                .Include(n => n.VaiTro)
                .Include(n => n.NhanVienDuAns)
                    .ThenInclude(nd => nd.MaDuAnNavigation)
                .FirstOrDefault(n => n.Id == id);
        }

        public void Update(NguoiDung entity)
        {
            _context.NguoiDungs.Update(entity);
            _context.SaveChanges();
        }

        public NguoiDung KiemTraDangNhap(string email, string matKhau)
        {
            return _context.NguoiDungs
                .FirstOrDefault(nd => nd.Email == email && nd.MatKhau == matKhau);
        }
    }

}
