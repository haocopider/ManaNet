using Microsoft.EntityFrameworkCore;
using QuanLyNhanSu.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanSu.Services
{
    public class VaiTroService
    {
        private readonly AppDbContext _context;

        public VaiTroService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách vai trò, bao gồm cả danh sách người dùng thuộc vai trò đó.
        /// </summary>
        /// <returns>Danh sách VaiTro</returns>
        public List<VaiTro> GetAll()
        {
            return _context.VaiTros
                .Include(v => v.NguoiDungs)
                .ToList();
        }
    }
}
