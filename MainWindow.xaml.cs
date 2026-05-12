using QuanLyNhanSu.Services;
using QuanLyNhanSu.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;



namespace QuanLyNhanSu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly NguoiDungService _nguoiDungService;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var storyboard = (Storyboard)FindResource("MarqueeStoryboard");
            storyboard.Begin();
        }


        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(e.ChangedButton == MouseButton.Left)
            {
                var row = e.Source as DataGridRow;
                ChitTietNguoiDungView ctnd = new ChitTietNguoiDungView(row.Item);
                ctnd.Owner = this;
                ctnd.Show();
            }
        }

        private void ThongKePage(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ThongKeView());
        }


        private void NhanVienPage(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DanhSachNhanVienView());
        }

        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            if (MainFrame.Content != null)
            {
                DefaultContent.Visibility = Visibility.Collapsed;
            }
            else
            {
                DefaultContent.Visibility = Visibility.Visible;
            }
        }

        private void CloseProgram(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chăc chắn thoát chương trình không?", "Thông báo xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
            else
            {
                return;
            }
        }

        private void HomePageButton(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = null;
        }
    }
}