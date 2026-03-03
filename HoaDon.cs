using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class HoaDon: Đại diện cho hóa đơn mua hàng
    /// Chứa các thông tin: mã hóa đơn, tên khách hàng, danh sách chi tiết, tổng tiền
    /// </summary>
    public class HoaDon
    {
        // Thuộc tính hóa đơn
        public string MaHD { get; set; }
        public string TenKH { get; set; }
        public DateTime NgayLap { get; set; }
        
        // Danh sách chi tiết hóa đơn (sử dụng List<ChiTietHoaDon>)
        public List<ChiTietHoaDon> DanhSachChiTiet { get; set; }
        
        // Alias for dsChiTiet compatibility
        public List<ChiTietHoaDon> dsChiTiet { get { return DanhSachChiTiet; } set { DanhSachChiTiet = value; } }
        
        public double TongTien { get; set; }

        /// <summary>
        /// Constructor không tham số
        /// </summary>
        public HoaDon()
        {
            MaHD = "";
            TenKH = "";
            DanhSachChiTiet = new List<ChiTietHoaDon>();
            TongTien = 0;
        }

        /// <summary>
        /// Constructor có tham số
        /// </summary>
        public HoaDon(string maHD, string tenKH)
        {
            MaHD = maHD;
            TenKH = tenKH;
            DanhSachChiTiet = new List<ChiTietHoaDon>();
            TongTien = 0;
        }

        /// <summary>
        /// Hàm nhập thông tin hóa đơn từ bàn phím
        /// </summary>
        public void Nhap()
        {
            Console.Write("Nhập mã hóa đơn: ");
            MaHD = Console.ReadLine();

            Console.Write("Nhập tên khách hàng: ");
            TenKH = Console.ReadLine();
        }

        /// <summary>
        /// Hàm thêm sản phẩm vào hóa đơn
        /// </summary>
        /// <param name="sp">Sản phẩm cần thêm</param>
        /// <param name="soLuongMua">Số lượng mua</param>
        public void ThemSanPham(SanPham sp, int soLuongMua)
        {
            // Tạo chi tiết hóa đơn mới
            ChiTietHoaDon ct = new ChiTietHoaDon(sp, soLuongMua);
            
            DanhSachChiTiet.Add(ct);
            
            // Cập nhật tổng tiền: TongTien = Gia * SoLuong
            TongTien += sp.Gia * soLuongMua;
        }

        /// <summary>
        /// Hàm tính lại tổng tiền
        /// </summary>
        public void TinhTongTien()
        {
            TongTien = 0;
            foreach (ChiTietHoaDon ct in DanhSachChiTiet)
            {
                TongTien += ct.TinhThanhTien();
            }
        }

        /// <summary>
        /// Hàm hiển thị thông tin hóa đơn
        /// </summary>
        public void Xuat()
        {
            Console.WriteLine("+{0}+{1}+{2}+", 
                new string('-', 15), new string('-', 25), new string('-', 15));
            Console.WriteLine("|{0,-15}|{1,-25}|{2,-15}|", 
                "Mã HD", "Tên khách hàng", "Tổng tiền");
            Console.WriteLine("+{0}+{1}+{2}+", 
                new string('-', 15), new string('-', 25), new string('-', 15));
            Console.WriteLine("|{0,-15}|{1,-25}|{2,-15}|", 
                MaHD, TenKH, TongTien.ToString("N0"));
            HienDuongKe();
            
            // Hiển thị chi tiết sản phẩm
            if (DanhSachChiTiet.Count > 0)
            {
                Console.WriteLine("\nChi tiết hóa đơn:");
                Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                    new string('-', 10), new string('-', 20), new string('-', 8), new string('-', 12));
                Console.WriteLine("|{0,-10}|{1,-20}|{2,-8}|{3,-12}|", 
                    "Mã SP", "Tên SP", "SL", "Thành tiền");
                Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                    new string('-', 10), new string('-', 20), new string('-', 8), new string('-', 12));
                
                foreach (ChiTietHoaDon ct in DanhSachChiTiet)
                {
                    Console.WriteLine("|{0,-10}|{1,-20}|{2,-8}|{3,-12}|", 
                        ct.SanPham.MaSP, 
                        ct.SanPham.TenSP, 
                        ct.SoLuong, 
                        ct.ThanhTien.ToString("N0"));
                }
                
                Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                    new string('-', 10), new string('-', 20), new string('-', 8), new string('-', 12));
            }
        }

        /// <summary>
        /// Hàm hiển thị dòng kẻ cuối bảng
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+", 
                new string('-', 15), new string('-', 25), new string('-', 15));
        }
    }
}

