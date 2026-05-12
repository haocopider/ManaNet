# 🏢 ManaNet - Hệ Thống Quản Lý Nhân Sự

**ManaNet** là một ứng dụng desktop chuyên nghiệp được phát triển trên nền tảng **WPF (.NET 8)**, cung cấp giải pháp toàn diện cho việc quản lý nhân sự, dự án và tiền lương trong doanh nghiệp.

## 🚀 Tính Năng Chính

* **Quản Lý Nhân Viên:** Thêm, sửa, xóa và tra cứu thông tin nhân viên chi tiết.
* **Cơ Cấu Tổ Chức:** Quản lý danh sách phòng ban và phân loại vai trò (Role) trong công ty.
* **Quản Lý Dự Án:** Theo dõi tiến độ dự án, phân bổ nhân sự và tính toán hoa hồng dự án.
* **Chấm Công & Tiền Lương:** * Tự động ghi nhận ngày công.
    * Tính toán bảng lương dựa trên lương cơ bản, phụ cấp và hoa hồng dự án.
* **Thống Kê & Báo Cáo:** Biểu đồ trực quan về chi phí lương, phân bổ nhân sự theo phòng ban thông qua Dashboard.

## 🛠️ Công Nghệ Sử Dụng

Dự án được xây dựng với các công nghệ hiện đại, đảm bảo tính ổn định và mở rộng:

* **Framework:** .NET 8.0 (WPF)
* **Kiến Trúc:** MVVM (Model-View-ViewModel) giúp tách biệt logic và giao diện.
* **Cơ Sở Dữ Liệu:** Microsoft SQL Server.
* **Thư Viện Hỗ Trợ:**
    * `Entity Framework Core 9.0`: Xử lý tầng dữ liệu (ORM).
    * `MaterialDesignThemes` & `MahApps.Metro`: Giao diện hiện đại, mượt mà.
    * `CommunityToolkit.Mvvm`: Hỗ trợ triển khai mẫu thiết kế MVVM nhanh chóng.
    * `LiveCharts`: Hiển thị biểu đồ thống kê sinh động.

## 📂 Cấu Trúc Dự Án

* `Models/`: Định nghĩa các thực thể (NguoiDung, PhongBan, DuAn, BangLuong...) và `AppDbContext`.
* `Views/`: Các cửa sổ XAML (LoginView, DanhSachNhanVienView, ThongKeView...).
* `ViewModels/`: Xử lý logic cho các View tương ứng.
* `Services/`: Lớp xử lý dữ liệu trung gian (NguoiDungService, BangLuongService...).
* `Helper/` & `Converter/`: Các tiện ích hỗ trợ định dạng tiền tệ, chuyển đổi đường dẫn ảnh và xử lý UI.

---
*Phát triển bởi haocopider*
