using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyNhanSu.Models;
using QuanLyNhanSu.Services;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace QuanLyNhanSu.ViewModels
{
    public partial class NguoiDungViewModel : ObservableObject
    {
        private readonly NguoiDungService _nguoiDungService;
        private readonly PhongBanService _phongBanService;
        private readonly VaiTroService _vaiTroService;

        [ObservableProperty]
        private ObservableCollection<NguoiDung> danhSachNguoiDung = new();

        [ObservableProperty]
        private ObservableCollection<PhongBan> danhSachPhongBan;

        [ObservableProperty]
        private ObservableCollection<VaiTro> danhSachVaiTro;

        [ObservableProperty]
        private NguoiDung? nguoiDungDangChon;

        public DateTime MaxDate => DateTime.Today;

        [ObservableProperty]
        private ObservableCollection<NguoiDung> danhSachNguoiDungHienThi;


        [ObservableProperty]
        private string searchText;
        partial void OnSearchTextChanged(string value) => LocNguoiDung();

        [ObservableProperty]
        private VaiTro selectedRole;
        partial void OnSelectedRoleChanged(VaiTro value) => LocNguoiDung();

        [ObservableProperty]
        private PhongBan selectedDepartment;
        partial void OnSelectedDepartmentChanged(PhongBan value) => LocNguoiDung();

        private void LocNguoiDung()
        {
            if (DanhSachNguoiDung == null) return;

            var ketQua = DanhSachNguoiDung.Where(nd =>
                (string.IsNullOrWhiteSpace(SearchText) || nd.HoTen?.ToLower().Contains(SearchText.ToLower()) == true) 
                 &&
                (SelectedDepartment == null || SelectedDepartment.Id == 0 ||
                 nd.MaPhongBan == SelectedDepartment.Id)
                 &&
                 (SelectedRole == null || SelectedRole.Id == 0 || nd.VaiTroId == SelectedRole.Id)
            );

            DanhSachNguoiDungHienThi.Clear();
            foreach (var nd in ketQua)
            {
                DanhSachNguoiDungHienThi.Add(nd);
            }
        }


        public NguoiDungViewModel(NguoiDungService nguoiDungService, PhongBanService phongBanService, VaiTroService vaiTroService)
        {
            _nguoiDungService = nguoiDungService;
            _phongBanService = phongBanService;
            _vaiTroService = vaiTroService;

            LoadData();
        }

        private void LoadData()
        {
            var phongBans = _phongBanService.GetAll();
            phongBans.Insert(0, new PhongBan { Id = 0, TenPhongBan = "Tất cả" });
            var vaiTros = _vaiTroService.GetAll();
            vaiTros.Insert(0, new VaiTro { Id = 0, TenVaiTro = "Tất cả" });

            DanhSachPhongBan = new ObservableCollection<PhongBan>(phongBans);
            DanhSachVaiTro = new ObservableCollection<VaiTro>(vaiTros);
            DanhSachNguoiDung = new ObservableCollection<NguoiDung>(_nguoiDungService.GetAll());
            DanhSachNguoiDungHienThi = new ObservableCollection<NguoiDung>(DanhSachNguoiDung);

            SelectedDepartment = DanhSachPhongBan[0]; // Mặc định là "Tất cả"
            SelectedRole = DanhSachVaiTro[0]; // Mặc định là "Tất cả"
        }

        [RelayCommand]
        private void MoFormChinhSuaNguoiDung()
        {
            if (NguoiDungDangChon == null) return;

            // Có thể clone ra object mới nếu bạn muốn tránh sửa trực tiếp
            MoFormNguoiDung();
        }
        private void MoFormNguoiDung()
        {
            var window = new Views.ThemNguoiDung
            {
                DataContext = this
            };
            window.Show();
        }

        [RelayCommand]
        private void LamMoi()
        {
            LoadData();
        }

        [RelayCommand]
        private void ThemNguoiDung()
        {
            var nguoiDungMoi = new NguoiDung
            {
                HoTen = "Người mới",
                DiaChi = "Chưa cập nhật",
                SoDienThoai = "0000000000",
                Email = "example@email.com",
                HinhAnh = null,
                MatKhau = "123456", // hoặc bạn có thể mã hóa mật khẩu nếu cần
                GioiTinh = "Nam",
                NgaySinh = DateTime.Now.AddYears(-20),
                MaPhongBan = 1,
                VaiTroId =1// Mặc định 20 tuổi
            };
            DanhSachNguoiDungHienThi.Add(nguoiDungMoi);

        }

        [RelayCommand]
        private void SuaNguoiDung()
        {
            if (NguoiDungDangChon.Id != 0)
            {
                // 1. Kiểm tra trống
                if (string.IsNullOrWhiteSpace(NguoiDungDangChon.HoTen))
                {
                    MessageBox.Show("Vui lòng nhập tên người dùng.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(NguoiDungDangChon.Email))
                {
                    MessageBox.Show("Vui lòng nhập email.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(NguoiDungDangChon.DiaChi))
                {
                    MessageBox.Show("Vui lòng nhập địa chỉ.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(NguoiDungDangChon.SoDienThoai))
                {
                    MessageBox.Show("Vui lòng nhập số điện thoại.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 2. Kiểm tra họ tên không chứa số
                if (NguoiDungDangChon.HoTen.Any(char.IsDigit))
                {
                    MessageBox.Show("Họ tên không được chứa số.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. Kiểm tra email có chứa '@' và ít nhất một '.'
                if (!NguoiDungDangChon.Email.Contains("@") || !NguoiDungDangChon.Email.Contains("."))
                {
                    MessageBox.Show("Email không hợp lệ. Vui lòng kiểm tra lại.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 4. Kiểm tra số điện thoại chỉ chứa chữ số và độ dài hợp lý (ví dụ 9–11 chữ số)
                if (!NguoiDungDangChon.SoDienThoai.All(char.IsDigit) ||
                    NguoiDungDangChon.SoDienThoai.Length < 9 ||
                    NguoiDungDangChon.SoDienThoai.Length > 11)
                {
                    MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập 9–11 chữ số.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Nếu hợp lệ thì cập nhật
                _nguoiDungService.Update(NguoiDungDangChon);
                MessageBox.Show("Cập nhật thông tin nhân viên thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Tương tự kiểm tra đầu vào khi thêm mới
                // (Có thể tách thành method riêng để tái sử dụng)
                if (string.IsNullOrWhiteSpace(NguoiDungDangChon.HoTen) ||
                    string.IsNullOrWhiteSpace(NguoiDungDangChon.Email) ||
                    string.IsNullOrWhiteSpace(NguoiDungDangChon.DiaChi) ||
                    string.IsNullOrWhiteSpace(NguoiDungDangChon.SoDienThoai) ||
                    NguoiDungDangChon.HoTen.Any(char.IsDigit) ||
                    !NguoiDungDangChon.Email.Contains("@") ||
                    !NguoiDungDangChon.Email.Contains(".") ||
                    !NguoiDungDangChon.SoDienThoai.All(char.IsDigit) ||
                    NguoiDungDangChon.SoDienThoai.Length < 9 ||
                    NguoiDungDangChon.SoDienThoai.Length > 11)
                {
                    MessageBox.Show("Vui lòng kiểm tra lại thông tin đầu vào.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _nguoiDungService.Add(NguoiDungDangChon);
                MessageBox.Show("Thêm nhân viên mới thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                OnPropertyChanged(nameof(DanhSachNguoiDungHienThi));
            }
        }

        [RelayCommand]
        private void XoaNguoiDung(int id)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa người dùng này không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                _nguoiDungService.Delete(id);
                LoadData();
            }
        }

        [RelayCommand]
        private void ChonAnh()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Chọn ảnh",
                Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                string sourcePath = openFileDialog.FileName;
                if (string.IsNullOrEmpty(sourcePath))
                    return;

                string imagesFolder = @"D:\My Project\wpfProject\QuanLyNhanSu\Images";
                Directory.CreateDirectory(imagesFolder); // Đảm bảo thư mục tồn tại

                string fileName = Path.GetFileName(sourcePath);
                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Nếu ảnh chưa tồn tại thì copy, nếu tồn tại thì bỏ qua
                if (!File.Exists(destinationPath))
                {
                    File.Copy(sourcePath, destinationPath);
                }

                // Gán đường dẫn hình ảnh cho đối tượng đang chọn
                if (NguoiDungDangChon != null)
                {
                    NguoiDungDangChon.HinhAnh = destinationPath;
                    OnPropertyChanged(nameof(NguoiDungDangChon));
                }
            }
        }

    }
}
