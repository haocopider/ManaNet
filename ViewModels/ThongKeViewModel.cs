using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyNhanSu.Models;
using QuanLyNhanSu.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace QuanLyNhanSu.ViewModels
{
    public partial class ThongKeViewModel : ObservableObject
    {
        private readonly NguoiDungService _nguoiDungService;
        private readonly PhongBanService _phongBanService;
        private readonly VaiTroService _vaiTroService;

        public DateTime MaxDate => DateTime.Today;

        private readonly BangLuongService _bangLuongService;

        [ObservableProperty]
        private ObservableCollection<BangLuong> danhSachBangLuong = new();

        [ObservableProperty]
        private ObservableCollection<BangLuong> danhSachBangLuongMoi = new();

        [ObservableProperty]
        private ObservableCollection<NguoiDung> danhSachNguoiDung = new();

        [ObservableProperty]
        private ObservableCollection<BangLuong> danhSachBangLuongHienThi = new();

        [ObservableProperty]
        private ObservableCollection<PhongBan> danhSachPhongBan = new();

        [ObservableProperty]
        private ObservableCollection<VaiTro> danhSachVaiTro = new();

        [ObservableProperty]
        private NguoiDung? nguoiDungDangChon;

        [ObservableProperty]
        private ObservableCollection<int> danhSachThang;

        [ObservableProperty]
        private ObservableCollection<int> danhSachNam;

        [ObservableProperty]
        private string searchText = string.Empty;
        partial void OnSearchTextChanged(string value) => LocNguoiDung();

        [ObservableProperty]
        private PhongBan selectedDepartment;
        partial void OnSelectedDepartmentChanged(PhongBan value) => LocNguoiDung();

        [ObservableProperty]
        private VaiTro selectedRole;
        partial void OnSelectedRoleChanged(VaiTro value) => LocNguoiDung();

        [ObservableProperty]
        private int selectedMonth = DateTime.Now.Month;
        partial void OnSelectedMonthChanged(int value) => LocNguoiDung();

        [ObservableProperty]
        private int selectedYear = DateTime.Now.Year;
        partial void OnSelectedYearChanged(int value) => LocNguoiDung();

        public ThongKeViewModel(
           NguoiDungService nguoiDungService,
           PhongBanService phongBanService,
           VaiTroService vaiTroService,
           BangLuongService bangLuongService)
        {
            _nguoiDungService = nguoiDungService;
            _phongBanService = phongBanService;
            _vaiTroService = vaiTroService;
            _bangLuongService = bangLuongService;

            LoadData();
        }

        [RelayCommand]
        private void LamMoi()
        {
            LoadData();
        }

        private int month = DateTime.Now.Month;
        private int year = DateTime.Now.Year;

        private void LoadData()
        {
            var phongBans = _phongBanService.GetAll();
            phongBans.Insert(0, new PhongBan { Id = 0, TenPhongBan = "Tất cả" });

            var vaiTros = _vaiTroService.GetAll();
            vaiTros.Insert(0, new VaiTro { Id = 0, TenVaiTro = "Tất cả" });

            DanhSachPhongBan = new ObservableCollection<PhongBan>(phongBans);
            DanhSachVaiTro = new ObservableCollection<VaiTro>(vaiTros);

            var nguoiDungs = _nguoiDungService.GetAll();
            DanhSachNguoiDung = new ObservableCollection<NguoiDung>(nguoiDungs);

            DanhSachBangLuong = new ObservableCollection<BangLuong>(_bangLuongService.GetAll());

            DanhSachThang = new ObservableCollection<int>(Enumerable.Range(1, 12));
            DanhSachNam = new ObservableCollection<int>(Enumerable.Range(2020, DateTime.Now.Year - 2020 + 1));

            if (DanhSachPhongBan.Count > 0)
                SelectedDepartment = DanhSachPhongBan[0];

            if (DanhSachVaiTro.Count > 0)
                SelectedRole = DanhSachVaiTro[0];

        }

        private void LocNguoiDung()
        {
            if (DanhSachBangLuong == null || DanhSachBangLuong.Count == 0)
                return;

            var ketQua = DanhSachBangLuong.Where(bl =>
                (string.IsNullOrWhiteSpace(SearchText) ||
                 bl.MaNguoiDungNavigation?.HoTen?.ToLower().Contains(SearchText.ToLower()) == true)
                &&
                (SelectedDepartment == null || SelectedDepartment.Id == 0 || bl.MaNguoiDungNavigation?.MaPhongBan == SelectedDepartment.Id)
                &&
                (SelectedRole == null || SelectedRole.Id == 0 || bl.MaNguoiDungNavigation?.VaiTroId == SelectedRole.Id)
                &&
                (bl.Thang == SelectedMonth && bl.Nam == SelectedYear)
            ).ToList();

            DanhSachBangLuongHienThi = new ObservableCollection<BangLuong>(ketQua);
        }

        private void TaoBangLuongMoi()
        {
            var bangLuongMoi = _bangLuongService.GetBangLuongByMonthAndYear(month-1, year);
            DanhSachBangLuongMoi = new ObservableCollection<BangLuong>(bangLuongMoi);


        }
    }
}
