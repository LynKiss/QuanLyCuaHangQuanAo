using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class SanPham: Đại diện cho sản phẩm quần áo trong cửa hàng
    /// Nâng cao: Thêm danh mục, lịch sử nhập/xuất kho
    /// </summary>
    public class SanPham
    {
        // Thuộc tính cơ bản
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string Size { get; set; }
        public string MauSac { get; set; }
        public double Gia { get; set; }
        public int SoLuong { get; set; }
        
        // Thuộc tính nâng cao
        public string DanhMuc { get; set; }  // Danh mục sản phẩm (áo, quần, váy...)
        public int SoLuongTonToiThieu { get; set; }  // Ngưỡng cảnh báo tồn kho thấp
        
        // Lịch sử nhập/xuất kho
        public List<LichSuKho> LichSuNhapXuat { get; set; }

        /// <summary>
        /// Constructor không tham số
        /// </summary>
        public SanPham()
        {
            MaSP = "";
            TenSP = "";
            Size = "";
            MauSac = "";
            Gia = 0;
            SoLuong = 0;
            DanhMuc = "";
            SoLuongTonToiThieu = 5;
            LichSuNhapXuat = new List<LichSuKho>();
        }

        /// <summary>
        /// Constructor có tham số
        /// </summary>
        public SanPham(string maSP, string tenSP, string size, string mauSac, double gia, int soLuong)
        {
            MaSP = maSP;
            TenSP = tenSP;
            Size = size;
            MauSac = mauSac;
            Gia = gia;
            SoLuong = soLuong;
            DanhMuc = "";
            SoLuongTonToiThieu = 5;
            LichSuNhapXuat = new List<LichSuKho>();
        }

        /// <summary>
        /// Constructor đầy đủ
        /// </summary>
        public SanPham(string maSP, string tenSP, string size, string mauSac, double gia, int soLuong, string danhMuc)
        {
            MaSP = maSP;
            TenSP = tenSP;
            Size = size;
            MauSac = mauSac;
            Gia = gia;
            SoLuong = soLuong;
            DanhMuc = danhMuc;
            SoLuongTonToiThieu = 5;
            LichSuNhapXuat = new List<LichSuKho>();
        }

        /// <summary>
        /// Hàm nhập thông tin sản phẩm từ bàn phím
        /// </summary>
        public void Nhap()
        {
            Console.Write("Nhập mã sản phẩm: ");
            MaSP = Console.ReadLine();

            Console.Write("Nhập tên sản phẩm: ");
            TenSP = Console.ReadLine();
            
            // Chọn danh mục
            Console.WriteLine("Chọn danh mục:");
            Console.WriteLine("  1. Áo");
            Console.WriteLine("  2. Quần");
            Console.WriteLine("  3. Váy");
            Console.WriteLine("  4. Áo khoác");
            Console.WriteLine("  5. Phụ kiện");
            Console.WriteLine("  6. Khác");
            int chonDM;
            if (int.TryParse(Console.ReadLine(), out chonDM))
            {
                switch (chonDM)
                {
                    case 1: DanhMuc = "Áo"; break;
                    case 2: DanhMuc = "Quần"; break;
                    case 3: DanhMuc = "Váy"; break;
                    case 4: DanhMuc = "Áo khoác"; break;
                    case 5: DanhMuc = "Phụ kiện"; break;
                    default: DanhMuc = "Khác"; break;
                }
            }

            Console.Write("Nhập size: ");
            Size = Console.ReadLine();

            Console.Write("Nhập màu sắc: ");
            MauSac = Console.ReadLine();

            // Nhập và kiểm tra giá
            double gia;
            do
            {
                Console.Write("Nhập giá (lớn hơn 0): ");
            } while (!double.TryParse(Console.ReadLine(), out gia) || gia <= 0);
            Gia = gia;

            // Nhập và kiểm tra số lượng
            int soLuong;
            do
            {
                Console.Write("Nhập số lượng (lớn hơn hoặc bằng 0): ");
            } while (!int.TryParse(Console.ReadLine(), out soLuong) || soLuong < 0);
            SoLuong = soLuong;
            
            // Ngưỡng cảnh báo
            Console.Write("Nhập ngưỡng cảnh báo tồn kho thấp (mặc định 5): ");
            int ngưỡng;
            if (int.TryParse(Console.ReadLine(), out ngưỡng) && ngưỡng > 0)
                SoLuongTonToiThieu = ngưỡng;
        }

        /// <summary>
        /// Kiểm tra tồn kho thấp
        /// </summary>
        public bool KiemTraTonKhoThap()
        {
            return SoLuong < SoLuongTonToiThieu;
        }

        /// <summary>
        /// Nhập kho - thêm số lượng
        /// </summary>
        public void NhapKho(int soLuong, string ghiChu)
        {
            SoLuong += soLuong;
            
            // Thêm vào lịch sử
            LichSuKho ls = new LichSuKho();
            ls.MaSP = MaSP;
            ls.Loai = "Nhập";
            ls.SoLuong = soLuong;
            ls.Ngay = DateTime.Now;
            ls.GhiChu = ghiChu;
            LichSuNhapXuat.Add(ls);
        }

        /// <summary>
        /// Xuất kho - trừ số lượng
        /// </summary>
        public void XuatKho(int soLuong, string ghiChu)
        {
            if (soLuong > SoLuong)
            {
                throw new Exception("Không đủ hàng trong kho!");
            }
            SoLuong -= soLuong;
            
            // Thêm vào lịch sử
            LichSuKho ls = new LichSuKho();
            ls.MaSP = MaSP;
            ls.Loai = "Xuất";
            ls.SoLuong = soLuong;
            ls.Ngay = DateTime.Now;
            ls.GhiChu = ghiChu;
            LichSuNhapXuat.Add(ls);
        }

        /// <summary>
        /// Hàm xuất thông tin sản phẩm ra màn hình
        /// </summary>
        public void Xuat()
        {
            string canhBao = KiemTraTonKhoThap() ? " ⚠️" : "";
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-8}|{3,-10}|{4,-12}|{5,-10}|{6,-12}|", 
                MaSP, TenSP, Size, MauSac, Gia.ToString("N0"), SoLuong + canhBao, DanhMuc);
        }

        /// <summary>
        /// Hàm hiển thị tiêu đề bảng sản phẩm
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+{6}+", 
                new string('-', 10), new string('-', 20), new string('-', 8), 
                new string('-', 10), new string('-', 12), new string('-', 10), new string('-', 12));
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-8}|{3,-10}|{4,-12}|{5,-10}|{6,-12}|", 
                "Mã SP", "Tên SP", "Size", "Màu sắc", "Giá", "Số lượng", "Danh mục");
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+{6}+", 
                new string('-', 10), new string('-', 20), new string('-', 8), 
                new string('-', 10), new string('-', 12), new string('-', 10), new string('-', 12));
        }

        /// <summary>
        /// Hàm hiển thị dòng kẻ cuối bảng
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+{6}+", 
                new string('-', 10), new string('-', 20), new string('-', 8), 
                new string('-', 10), new string('-', 12), new string('-', 10), new string('-', 12));
        }

        /// <summary>
        /// Chuyển đổi sang chuỗi lưu file
        /// </summary>
        public string ToStringLuu()
        {
            return MaSP + "|" + TenSP + "|" + Size + "|" + MauSac + "|" + Gia + "|" + SoLuong + "|" + DanhMuc + "|" + SoLuongTonToiThieu;
        }

        /// <summary>
        /// Parse từ chuỗi file
        /// </summary>
        public static SanPham Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 6)
            {
                SanPham sp = new SanPham(
                    parts[0],  // MaSP
                    parts[1],  // TenSP
                    parts[2],  // Size
                    parts[3],  // MauSac
                    double.Parse(parts[4]),  // Gia
                    int.Parse(parts[5])     // SoLuong
                );
                if (parts.Length >= 7) sp.DanhMuc = parts[6];
                if (parts.Length >= 8) sp.SoLuongTonToiThieu = int.Parse(parts[7]);
                return sp;
            }
            return new SanPham();
        }
    }

    /// <summary>
    /// Class LichSuKho: Lịch sử nhập/xuất kho
    /// </summary>
    public class LichSuKho
    {
        public string MaSP { get; set; }
        public string Loai { get; set; }  // "Nhập" hoặc "Xuất"
        public int SoLuong { get; set; }
        public DateTime Ngay { get; set; }
        public string GhiChu { get; set; }

        public LichSuKho()
        {
            MaSP = "";
            Loai = "";
            SoLuong = 0;
            Ngay = DateTime.Now;
            GhiChu = "";
        }

        public void Xuat()
        {
            string icon = Loai == "Nhập" ? "📥" : "📤";
            Console.WriteLine("  {0} [{1}] - {2} sản phẩm - {3} - {4}", 
                icon, Ngay.ToString("dd/MM/yyyy HH:mm"), SoLuong, Loai, GhiChu);
        }
    }
}

