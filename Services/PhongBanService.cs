using QuanLyNhanSu.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Services
{
    public class PhongBanService 
    {
        private readonly AppDbContext _context;

        public PhongBanService(AppDbContext context)
        {
            _context = context;
        }

        public void Add(PhongBan entity)
        {
            _context.PhongBans.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var phongBan = _context.PhongBans.Find(id);
            if (phongBan != null)
            {
                _context.PhongBans.Remove(phongBan);
                _context.SaveChanges();
            }
        }

        public List<PhongBan> GetAll()
        {
            return _context.PhongBans.Include(p => p.NguoiDungs)
                .ToList();
        }

        public PhongBan? GetById(int id)
        {
            return _context.PhongBans.Find(id);
        }

        public void Update(PhongBan entity)
        {
            _context.PhongBans.Update(entity);
            _context.SaveChangesAsync();
        }
    }
}
