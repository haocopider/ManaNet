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
using System.Windows.Shapes;

namespace QuanLyNhanSu.Views
{
    /// <summary>
    /// Interaction logic for ChinhSuaLuongView.xaml
    /// </summary>
    public partial class ChinhSuaLuongView : Window
    {
        public ChinhSuaLuongView(BangLuong bangLuong, BangLuongService bangLuongService)
        {
            InitializeComponent();
            DataContext = new ChinhSuaLuongViewModel(bangLuong.MaNguoiDung ?? 0, bangLuongService);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
