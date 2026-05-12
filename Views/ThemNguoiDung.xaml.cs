using QuanLyNhanSu.Models;
using QuanLyNhanSu.Services;
using QuanLyNhanSu.ViewModels;
using System.Windows;


namespace QuanLyNhanSu.Views
{
    /// <summary>
    /// Interaction logic for ThemNguoiDung.xaml
    /// </summary>
    public partial class ThemNguoiDung : Window
    {
        public ThemNguoiDung()
        {
            InitializeComponent();
            var context = new AppDbContext(); // hoặc inject qua DI nếu bạn cấu hình sẵn
            var ndService = new NguoiDungService(context);
            var pbService = new PhongBanService(context);
            var vtService = new VaiTroService(context);
            DataContext = new NguoiDungViewModel(ndService, pbService, vtService);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
