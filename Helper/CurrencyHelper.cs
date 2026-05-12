using System.Globalization;
using System.Windows.Data;

namespace QuanLyNhanSu.Helper
{
    public class CurrencyConverter : IValueConverter
    {
        private static readonly CultureInfo _vietnamCulture = new CultureInfo("vi-VN");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double dbl)
                return string.Format(_vietnamCulture, "{0:C0}", dbl);
            if (value is float flt)
                return string.Format(_vietnamCulture, "{0:C0}", flt);
            if (value is int i)
                return string.Format(_vietnamCulture, "{0:C0}", i);
            return value?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var str = value?.ToString();
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            // Xóa ký hiệu tiền tệ, dấu phân cách, khoảng trắng
            str = str.Replace("₫", "")
                     .Replace("VNĐ", "")
                     .Replace(",", "")
                     .Replace(".", "")
                     .Trim();

            // Ép kiểu tương ứng
            if (double.TryParse(str, out var result))
            {
                if (targetType == typeof(float))
                    return (float)result;
                if (targetType == typeof(int))
                    return (int)result;
                return result; // mặc định trả về double
            }

            return 0;
        }
    }
}
