using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class KhachHang: Đại diện cho khách hàng của cửa hàng
    /// Nâng cao: Phân loại VIP, tích điểm, lịch sử mua hàng
    /// </summary>
    public class KhachHang
    {
        // Thuộc tính cơ bản
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SDT { get; set; }
        
        // Thuộc tính nâng cao
        public string LoaiKhach { get; set; }  // "Thuong", "VIP", "VIP+"
        public int DiemTichLuy { get; set; }  // Điểm tích lũy
        public double TongMua { get; set; }   // Tổng tiền đã mua
        
        // Lịch sử mua hàng (lưu mã hóa đơn)
        public List<string> LichSuMuaHang { get; set; }

        /// <summary>
        /// Constructor không tham số
        /// </summary>
        public KhachHang()
        {
            MaKH = "";
            TenKH = "";
            SDT = "";
            LoaiKhach = "Thuong";
            DiemTichLuy = 0;
            TongMua = 0;
            LichSuMuaHang = new List<string>();
        }

        /// <summary>
        /// Constructor có tham số
        /// </summary>
        public KhachHang(string maKH, string tenKH, string sdt)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SDT = sdt;
            LoaiKhach = "Thuong";
            DiemTichLuy = 0;
            TongMua = 0;
            LichSuMuaHang = new List<string>();
        }

        /// <summary>
        /// Constructor đầy đủ
        /// </summary>
        public KhachHang(string maKH, string tenKH, string sdt, string loaiKhach, int diemTichLuy, double tongMua)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SDT = sdt;
            LoaiKhach = loaiKhach;
            DiemTichLuy = diemTichLuy;
            TongMua = tongMua;
            LichSuMuaHang = new List<string>();
        }

        /// <summary>
        /// Hàm nhập thông tin khách hàng từ bàn phím
        /// </summary>
        public void Nhap()
        {
            Console.Write("Nhập mã khách hàng: ");
            MaKH = Console.ReadLine();

            Console.Write("Nhập tên khách hàng: ");
            TenKH = Console.ReadLine();

            Console.Write("Nhập số điện thoại: ");
            SDT = Console.ReadLine();
            
            LoaiKhach = "Thuong";
            DiemTichLuy = 0;
            TongMua = 0;
        }

        /// <summary>
        /// Cập nhật loại khách hàng dựa trên tổng mua
        /// </summary>
        public void CapNhatLoaiKhach()
        {
            if (TongMua >= 10000000)  // 10 triệu
                LoaiKhach = "VIP+";
            else if (TongMua >= 5000000)  // 5 triệu
                LoaiKhach = "VIP";
            else
                LoaiKhach = "Thuong";
        }

        /// <summary>
        /// Tích điểm khi mua hàng (1 điểm = 1000 VND)
        /// </summary>
        public void TichDiem(double soTien)
        {
            int diem = (int)(soTien / 1000);
            DiemTichLuy += diem;
            TongMua += soTien;
            CapNhatLoaiKhach();
        }

        /// <summary>
        /// Quy đổi điểm thành tiền (100 điểm = 10,000 VND)
        /// </summary>
        public double QuyDoiDiem(int diem)
        {
            return diem * 100;  // Mỗi điểm = 1000 VND
        }

        /// <summary>
        /// Lấy phần trăm giảm giá theo loại khách
        /// </summary>
        public double GetPhanTramGiam()
        {
            switch (LoaiKhach)
            {
                case "VIP+": return 20;
                case "VIP": return 15;
                default: return 0;
            }
        }

        /// <summary>
        /// Tính giá sau giảm giá
        /// </summary>
        public double TinhGiaSauGiam(double giaGoc)
        {
            double phanTramGiam = GetPhanTramGiam();
            return giaGoc * (1 - phanTramGiam / 100);
        }

        /// <summary>
        /// Thêm hóa đơn vào lịch sử
        /// </summary>
        public void ThemHoaDon(string maHD)
        {
            LichSuMuaHang.Add(maHD);
        }

        /// <summary>
        /// Hàm xuất thông tin khách hàng ra màn hình
        /// </summary>
        public void Xuat()
        {
            string loai = LoaiKhach == "VIP+" ? "⭐ VIP+" : (LoaiKhach == "VIP" ? "★ VIP" : "");
            Console.WriteLine("|{0,-15}|{1,-25}|{2,-15}|{3,-10}|{4,-10}|{5,-15}|", 
                MaKH, TenKH, SDT, LoaiKhach, DiemTichLuy, TongMua.ToString("N0"));
        }

        /// <summary>
        /// Hàm hiển thị tiêu đề bảng khách hàng (nâng cao)
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 15), new string('-', 25), new string('-', 15), 
                new string('-', 10), new string('-', 10), new string('-', 15));
            Console.WriteLine("|{0,-15}|{1,-25}|{2,-15}|{3,-10}|{4,-10}|{5,-15}|", 
                "Mã KH", "Tên khách hàng", "Số điện thoại", "Loại", "Điểm", "Tổng mua");
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 15), new string('-', 25), new string('-', 15), 
                new string('-', 10), new string('-', 10), new string('-', 15));
        }

        /// <summary>
        /// Hàm hiển thị dòng kẻ cuối bảng
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 15), new string('-', 25), new string('-', 15), 
                new string('-', 10), new string('-', 10), new string('-', 15));
        }

        /// <summary>
        /// Chuyển đổi sang chuỗi lưu file (nâng cao)
        /// </summary>
        public string ToStringLuu()
        {
            return MaKH + "|" + TenKH + "|" + SDT + "|" + LoaiKhach + "|" + DiemTichLuy + "|" + TongMua;
        }

        /// <summary>
        /// Parse từ chuỗi file
        /// </summary>
        public static KhachHang Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 6)
            {
                return new KhachHang(
                    parts[0],    // MaKH
                    parts[1],    // TenKH
                    parts[2],    // SDT
                    parts[3],    // LoaiKhach
                    int.Parse(parts[4]),   // DiemTichLuy
                    double.Parse(parts[5]) // TongMua
                );
            }
            return new KhachHang(parts[0], parts[1], parts[2]);
        }
    }
}

