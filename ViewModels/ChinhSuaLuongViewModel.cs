using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyNhanSu.Models;
using QuanLyNhanSu.Services;
using System.Collections.ObjectModel;
using System.Windows;


namespace QuanLyNhanSu.ViewModels
{
    public partial class ChinhSuaLuongViewModel : ObservableObject
    {
        private readonly BangLuongService _bangLuongService;

        [ObservableProperty]
        private ObservableCollection<BangLuong> danhSachLuong;

        public BangLuong LuongDaiDien => DanhSachLuong.Where(l => l.Thang == DateTime.Now.Month && l.Nam == DateTime.Now.Year).FirstOrDefault();

        public ChinhSuaLuongViewModel(int nguoiDungId, BangLuongService bangLuongService)
        {
            _bangLuongService = bangLuongService;
            DanhSachLuong = new ObservableCollection<BangLuong>(_bangLuongService.GetById(nguoiDungId));
        }

        public void CapNhatLuong(BangLuong luongCapNhat)
        {
            if (luongCapNhat == null) return;

            _bangLuongService.Update(luongCapNhat);
        }

        [RelayCommand]
        public void Luu()
        {
            if (LuongDaiDien != null)
            {
                // Kiểm tra các giá trị không hợp lệ
                if (LuongDaiDien.Luong <= 0)
                {
                    MessageBox.Show("Lương phải lớn hơn 0!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (LuongDaiDien.Thuong < 0)
                {
                    MessageBox.Show("Thưởng không được âm!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (LuongDaiDien.SoGioLam <= 0)
                {
                    MessageBox.Show("Số giờ làm phải lớn hơn 0!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Nếu hợp lệ thì lưu
                CapNhatLuong(LuongDaiDien);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                OnPropertyChanged(nameof(DanhSachLuong));
            }
            else
            {
                MessageBox.Show("Không có bảng lương nào để cập nhật!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
