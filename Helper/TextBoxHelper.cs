using System.Windows.Controls;
using System.Windows;

namespace QuanLyNhanSu.Helper
{
    public static class TextBoxHelper
    {
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.RegisterAttached("Placeholder", typeof(string), typeof(TextBoxHelper), new PropertyMetadata(string.Empty, OnPlaceholderChanged));

        public static string GetPlaceholder(TextBox textBox) => (string)textBox.GetValue(PlaceholderProperty);

        public static void SetPlaceholder(TextBox textBox, string value) => textBox.SetValue(PlaceholderProperty, value);

        private static void OnPlaceholderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.GotFocus += (s, args) => { if (textBox.Text == (string)e.NewValue) textBox.Text = ""; };
                textBox.LostFocus += (s, args) => { if (string.IsNullOrWhiteSpace(textBox.Text)) textBox.Text = (string)e.NewValue; };

                // Hiển thị placeholder khi TextBox khởi tạo
                if (string.IsNullOrWhiteSpace(textBox.Text))
                    textBox.Text = (string)e.NewValue;
            }
        }
    }
}
