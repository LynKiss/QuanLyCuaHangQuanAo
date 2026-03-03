# CHƯƠNG TRÌNH QUẢN LÝ CỬA HÀNG QUẦN ÁO

## 📋 Giới thiệu tổng quan

Chương trình quản lý cửa hàng quần áo là ứng dụng Console Application được viết bằng ngôn ngữ C# với phiên bản .NET 9.0. Dự án áp dụng mô hình lập trình hướng đối tượng (OOP) và sử dụng cấu trúc dữ liệu List<T> để lưu trữ dữ liệu tạm thời trong bộ nhớ.

### Đặc điểm nổi bật:

- 🎯 Giao diện tiếng Việt có dấu đầy đủ
- 🎨 Menu điều hướng bằng phím lên/xuống (↑↓)
- 💻 Giao diện Console với màu sắc đẹp mắt
- 🔧 Không sử dụng database (lưu trữ trong RAM)
- 📚 Minh họa các khái niệm OOP cơ bản

---

## 📁 Cấu trúc dự án

```
QuanLyCuaHangQuanAo/
├── Program.cs                 # Điểm khởi đầu của chương trình
├── Menu.cs                   # Class hiển thị và xử lý menu điều hướng
├── XuLy.cs                   # Class xử lý các chức năng nghiệp vụ
├── SanPham.cs                # Class đại diện cho sản phẩm
├── KhachHang.cs              # Class đại diện cho khách hàng
├── HoaDon.cs                 # Class đại diện cho hóa đơn
├── ChiTietHoaDon.cs         # Class chi tiết hóa đơn
├── NhanVien.cs               # Class đại diện cho nhân viên
├── TaiKhoan.cs               # Class đại diện cho tài khoản
├── LuuTru.cs                 # Class lưu trữ dữ liệu ra file
├── QuanLyCuaHangQuanAo.csproj # File cấu hình dự án
└── README.md                 # File tài liệu hướng dẫn
```

---

## 🏗️ Thiết kế OOP

### 1. Class SanPham (Sản phẩm)

```csharp
public class SanPham
{
    public string MaSP { get; set; }      // Mã sản phẩm
    public string TenSP { get; set; }      // Tên sản phẩm
    public string Size { get; set; }       // Kích thước
    public string MauSac { get; set; }      // Màu sắc
    public double Gia { get; set; }         // Đơn giá
    public int SoLuong { get; set; }        // Số lượng tồn kho

    // Phương thức
    public void Nhap()                      // Nhập thông tin từ bàn phím
    public void Xuat()                       // Hiển thị thông tin ra màn hình
    public static void HienTieuDe()          // Hiển thị tiêu đề bảng
    public static void HienDuongKe()         // Hiển thị dòng kẻ
    public string ToStringLuu()               // Chuyển đổi sang chuỗi lưu file
    public static SanPham Parse(string line)  // Parse từ chuỗi file
}
```

### 2. Class KhachHang (Khách hàng)

```csharp
public class KhachHang
{
    public string MaKH { get; set; }         // Mã khách hàng
    public string TenKH { get; set; }         // Tên khách hàng
    public string SDT { get; set; }           // Số điện thoại

    // Phương thức
    public void Nhap()                        // Nhập thông tin
    public void Xuat()                         // Hiển thị thông tin
    public static void HienTieuDe()            // Hiển thị tiêu đề bảng
    public static void HienDuongKe()           // Hiển thị dòng kẻ
    public string ToStringLuu()                // Chuyển đổi sang chuỗi lưu file
    public static KhachHang Parse(string line)  // Parse từ chuỗi file
}
```

### 3. Class HoaDon (Hóa đơn)

```csharp
public class HoaDon
{
    public string MaHD { get; set; }                    // Mã hóa đơn
    public string TenKH { get; set; }                   // Tên khách hàng
    public DateTime NgayLap { get; set; }               // Ngày lập hóa đơn
    public List<ChiTietHoaDon> DanhSachChiTiet { get; set; } // Danh sách chi tiết
    public List<ChiTietHoaDon> dsChiTiet { get; set; } // Alias cho tương thích
    public double TongTien { get; set; }                // Tổng tiền hóa đơn

    // Phương thức
    public void Nhap()                                  // Nhập thông tin
    public void ThemSanPham(SanPham sp, int soLuongMua) // Thêm sản phẩm vào hóa đơn
    public void TinhTongTien()                          // Tính tổng tiền
    public void Xuat()                                   // Hiển thị hóa đơn
    public static void HienDuongKe()                    // Hiển thị dòng kẻ
    public string ToStringLuu()                         // Chuyển đổi sang chuỗi lưu file
    public static HoaDon Parse(string line)            // Parse từ chuỗi file
}
```

### 4. Class ChiTietHoaDon (Chi tiết hóa đơn)

```csharp
public class ChiTietHoaDon
{
    public string MaHD { get; set; }          // Mã hóa đơn
    public string MaSP { get; set; }          // Mã sản phẩm
    public int SoLuong { get; set; }           // Số lượng mua
    public double DonGia { get; set; }         // Đơn giá
    public double ThanhTien { get; set; }      // Thành tiền (Số lượng × Đơn giá)
    public SanPham SanPham { get; set; }       // Đối tượng sản phẩm

    // Phương thức
    public double TinhThanhTien()              // Tính thành tiền
}
```

### 5. Class NhanVien (Nhân viên)

```csharp
public class NhanVien
{
    public string MaNV { get; set; }           // Mã nhân viên
    public string TenNV { get; set; }         // Tên nhân viên
    public string SDT { get; set; }           // Số điện thoại
    public string ChucVu { get; set; }         // Chức vụ

    // Phương thức
    public void Nhap()                         // Nhập thông tin
    public void Xuat()                          // Hiển thị thông tin
    public static void HienTieuDe()            // Hiển thị tiêu đề bảng
    public static void HienDuongKe()           // Hiển thị dòng kẻ
    public string ToStringLuu()                // Chuyển đổi sang chuỗi lưu file
    public static NhanVien Parse(string line) // Parse từ chuỗi file
}
```

### 6. Class TaiKhoan (Tài khoản)

```csharp
public class TaiKhoan
{
    public string TenDangNhap { get; set; }    // Tên đăng nhập
    public string MatKhau { get; set; }       // Mật khẩu
    public string VaiTro { get; set; }        // Vai trò (Admin/NhanVien)

    // Phương thức
    public void Nhap()                        // Nhập thông tin
    public void Xuat()                         // Hiển thị thông tin
    public bool LaAdmin()                     // Kiểm tra có phải Admin không
    public string ToStringLuu()               // Chuyển đổi sang chuỗi lưu file
    public static TaiKhoan Parse(string line) // Parse từ chuỗi file
}
```

---

## ✨ Các chức năng hiện có

### 1. 📦 Quản lý sản phẩm

- ✅ Thêm sản phẩm mới (kiểm tra trùng mã, giá > 0, số lượng >= 0)
- ✅ Hiển thị danh sách sản phẩm dạng bảng
- ✅ Sửa thông tin sản phẩm theo mã
- ✅ Xóa sản phẩm theo mã
- ✅ Tìm kiếm sản phẩm theo tên
- ✅ Sắp xếp sản phẩm theo giá (tăng dần)

### 2. 👥 Quản lý khách hàng

- ✅ Thêm khách hàng mới (kiểm tra trùng mã)
- ✅ Hiển thị danh sách khách hàng
- ✅ Tìm kiếm khách hàng theo tên

### 3. 🧾 Quản lý hóa đơn

- ✅ Tạo hóa đơn mới
- ✅ Chọn khách hàng từ danh sách
- ✅ Thêm sản phẩm vào hóa đơn (kiểm tra tồn kho)
- ✅ Tự động trừ số lượng tồn kho
- ✅ Tự động tính tổng tiền
- ✅ Hiển thị danh sách hóa đơn

### 4. 📊 Thống kê

- ✅ Tổng doanh thu tất cả hóa đơn
- ✅ Sản phẩm bán nhiều nhất

### 5. 💾 Lưu trữ dữ liệu

- ✅ Lưu dữ liệu ra file text
- ✅ Đọc dữ liệu từ file khi khởi động

---

## 🚀 Hướng dẫn sử dụng

### Cách chạy chương trình

1. **Mở Terminal** tại thư mục dự án:

   ```bash
   cd "đường_dẫn_đến_thư_mục_dự_án"
   ```

2. **Chạy chương trình:**

   ```bash
   dotnet run
   ```

3. **Sử dụng menu:**
   - Nhấn **Enter** để bắt đầu
   - Sử dụng **phím ↑ ↓** để di chuyển giữa các lựa chọn
   - Nhấn **Enter** để chọn chức năng
   - Nhấn **Enter** để tiếp tục sau khi thực hiện xong chức năng

---

## 🔧 Tính năng có thể thêm để tăng điểm

### Cấp độ 1: Cơ bản (Dễ) - +1-2 điểm

#### 1.1 Quản lý nhân viên

- Thêm/Sửa/Xóa/Tìm kiếm nhân viên
- Phân quyền Admin/Nhân viên
- Đăng nhập/Đăng ký tài khoản

#### 1.2 Bổ sung tính năng sản phẩm

- Lọc sản phẩm theo danh mục
- Sắp xếp theo nhiều tiêu chí (tên, số lượng)
- Tìm kiếm nâng cao (theo mã, giá, màu)

#### 1.3 Báo cáo thống kê

- Thống kê doanh thu theo ngày
- Thống kê doanh thu theo tháng
- Top 5 sản phẩm bán chạy nhất

### Cấp độ 2: Trung bình (Trung bình) - +2-3 điểm

#### 2.1 Quản lý kho hàng

- Cảnh báo tồn kho thấp
- Nhập/xuất kho
- Lịch sử nhập/xuất hàng

#### 2.2 Khuyến mãi/Giảm giá

- Chương trình giảm giá theo %
- Giảm giá cho khách VIP
- Mã giảm giá

#### 2.3 Quản lý khách hàng nâng cao

- Phân loại khách hàng (VIP, Thường)
- Tích điểm thưởng
- Lịch sử mua hàng

#### 2.4 Xuất/Nhập file

- Xuất danh sách ra Excel
- Nhập dữ liệu từ Excel
- In hóa đơn ra file text

### Cấp độ 3: Nâng cao (Khó) - +3-5 điểm

#### 3.1 Bảo mật

- Mã hóa mật khẩu
- Phân quyền chi tiết
- Ghi log hoạt động

#### 3.2 Báo cáo thông minh

- Biểu đồ doanh thu (sử dụng thư viện)
- Dự đoán xu hướng
- Báo cáo tự động

## 📝 Mã nguồn mẫu tính năng thêm

### Ví dụ 1: Thống kê theo ngày (Cấp độ 1)

```csharp
/// <summary>
/// Thống kê doanh thu theo ngày
/// </summary>
public void ThongKeDoanhThuTheoNgay()
{
    Console.Write("Nhập ngày (dd/MM/yyyy): ");
    string ngayStr = Console.ReadLine();

    DateTime ngay;
    if (!DateTime.TryParseExact(ngayStr, "dd/MM/yyyy",
        null, System.Globalization.DateTimeStyles.None, out ngay))
    {
        Console.WriteLine("Ngày không hợp lệ!");
        return;
    }

    var hdNgay = dsHoaDon.Where(hd => hd.NgayLap.Date == ngay.Date).ToList();
    double doanhThu = hdNgay.Sum(hd => hd.TongTien);

    Console.WriteLine($"Ngày: {ngay:dd/MM/yyyy}");
    Console.WriteLine($"Số hóa đơn: {hdNgay.Count}");
    Console.WriteLine($"Doanh thu: {doanhThu.ToString("N0")} VND");
}
```

### Ví dụ 2: Cảnh báo tồn kho thấp (Cấp độ 2)

```csharp
/// <summary>
/// Kiểm tra và cảnh báo tồn kho thấp
/// </summary>
public void KiemTraTonKhoThap()
{
    var dsTonKhoThap = dsSanPham.Where(sp => sp.SoLuong < 5).ToList();

    if (dsTonKhoThap.Count == 0)
    {
        Console.WriteLine("Tất cả sản phẩm đều có tồn kho đủ!");
        return;
    }

    Console.WriteLine("\n=== CẢNH BÁO TỒN KHO THẤP ===");
    foreach (var sp in dsTonKhoThap)
    {
        Console.WriteLine($"⚠️ {sp.TenSP} - Còn {sp.SoLuong} sản phẩm");
    }
}
```

### Ví dụ 3: Chương trình giảm giá (Cấp độ 2)

```csharp
/// <summary>
/// Tính giá sau giảm giá
/// </summary>
public double TinhGiaSauGiam(double giaGoc, double phanTramGiam)
{
    return giaGoc * (1 - phanTramGiam / 100);
}

/// <summary>
/// Áp dụng giảm giá cho khách VIP
/// </summary>
public double TinhGiaKhachVIP(double giaGoc, string loaiKhach)
{
    switch (loaiKhach)
    {
        case "VIP":   return TinhGiaSauGiam(giaGoc, 15); // Giảm 15%
        case "VIP+":  return TinhGiaSauGiam(giaGoc, 20); // Giảm 20%
        default:      return giaGoc; // Không giảm
    }
}
```

---

## 🔧 Yêu cầu kỹ thuật

| Thông số        | Giá trị                      |
| --------------- | ---------------------------- |
| Ngôn ngữ        | C#                           |
| .NET SDK        | 9.0                          |
| Mô hình         | OOP                          |
| Database        | Không (List<T> trong RAM)    |
| UI              | Console Application          |
| IDE khuyến nghị | Visual Studio 2022 / VS Code |

---

## 📌 Các lưu ý khi phát triển thêm

1. **UTF-8 Encoding**: Luôn thiết lập UTF-8 cho Console để hiển thị tiếng Việt:

   ```csharp
   Console.OutputEncoding = System.Text.Encoding.UTF8;
   Console.InputEncoding = System.Text.Encoding.UTF8;
   ```

2. **Nullable Reference Types**: Có thể bỏ qua các cảnh báo nullable warning vì đây là tính năng mới của C# 8.0+

3. **Xử lý ngoại lệ**: Nên thêm try-catch để xử lý lỗi khi đọc/ghi file

4. **Validation**: Luôn kiểm tra dữ liệu nhập vào trước khi xử lý

---

## 📞 Hỗ trợ

Nếu có thắc mắc về code hoặc cần hướng dẫn thêm, vui lòng liên hệ qua các kênh:

- Email: [địa_chỉ_email]
- GitHub: [link_github]

---

## 📄 Giấy phép

Dự án được xây dựng với mục đích học tập và minh họa lập trình hướng đối tượng trong C#.

---

**Tác giả**: [Tên tác giả]
**Phiên bản**: 1.0.0
**Ngày cập nhật**: 2024

---

_Chúc các bạn học tập và làm bài tập hiệu quả! 📚_
