using QuanLyNhanSu.Models;
using QuanLyNhanSu.Services;
using QuanLyNhanSu.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLyNhanSu.Views
{
    /// <summary>
    /// Interaction logic for DanhSachNhanVienView.xaml
    /// </summary>
    public partial class DanhSachNhanVienView : Page
    {
        public DanhSachNhanVienView()
        {
            InitializeComponent();
            var context = new AppDbContext(); // hoặc inject qua DI nếu bạn cấu hình sẵn
            var ndService = new NguoiDungService(context);
            var pbService = new PhongBanService(context);
            var vtService = new VaiTroService(context);
            DataContext = new NguoiDungViewModel(ndService, pbService, vtService);
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                var row = e.Source as DataGridRow;
                ChitTietNguoiDungView ctnd = new ChitTietNguoiDungView(row.Item);
                ctnd.Show();
            }
        }
    }
}
