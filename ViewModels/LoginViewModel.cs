using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyNhanSu.Services;
using QuanLyNhanSu.Views;
using System.Windows;

namespace QuanLyNhanSu.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly NguoiDungService _nguoiDungService;

        public LoginViewModel(NguoiDungService nguoiDungService)
        {
            _nguoiDungService = nguoiDungService;
        }

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [RelayCommand]
        private void DangNhap()
        {
            var nguoiDung = _nguoiDungService.KiemTraDangNhap(Email, Password);
            if (nguoiDung != null)
            {
                MessageBox.Show($"Đăng nhập thành công! Xin chào {nguoiDung.HoTen}");

                // Mở MainWindow
                var mainWindow = new MainWindow();
                mainWindow.Show();

                // Đóng cửa sổ đăng nhập
                Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(w => w is LoginView)?
                    .Close();
            }
            else
            {
                MessageBox.Show("Email hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
