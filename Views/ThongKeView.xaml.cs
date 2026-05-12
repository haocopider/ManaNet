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
    /// Interaction logic for ThongKeView.xaml
    /// </summary>
    public partial class ThongKeView : Page
    {
        private readonly BangLuongService _blService;

        public ThongKeView()
        {
            InitializeComponent();

            var context = new AppDbContext(); // hoặc inject qua DI
            var ndService = new NguoiDungService(context);
            var vtService = new VaiTroService(context);
            var pbService = new PhongBanService(context);
            _blService = new BangLuongService(context); // gán vào field

            DataContext = new ThongKeViewModel(ndService, pbService, vtService, _blService);
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var row = e.Source as DataGridRow;
            if (row?.Item is BangLuong bangLuong)
            {
                var window = new ChinhSuaLuongView(bangLuong, _blService);
                window.Show();
            }
        }
    }
}
