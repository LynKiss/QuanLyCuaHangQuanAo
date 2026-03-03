using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class ChiTietHoaDon: Đại diện cho chi tiết một sản phẩm trong hóa đơn
    /// Chứa thông tin sản phẩm và số lượng mua
    /// </summary>
    public class ChiTietHoaDon
    {
        // Thuộc tính
        public string MaHD { get; set; }
        public string MaSP { get; set; }
        public int SoLuong { get; set; }
        public double DonGia { get; set; }
        public double ThanhTien { get; set; }
        
        // SanPham object for display purposes
        public SanPham SanPham { get; set; }

        /// <summary>
        /// Constructor không tham số
        /// </summary>
        public ChiTietHoaDon()
        {
            MaHD = "";
            MaSP = "";
            SoLuong = 0;
            DonGia = 0;
            ThanhTien = 0;
            SanPham = new SanPham();
        }

        /// <summary>
        /// Constructor có tham số (sử dụng SanPham object)
        /// </summary>
        public ChiTietHoaDon(SanPham sanPham, int soLuong)
        {
            MaHD = "";
            MaSP = sanPham.MaSP;
            SoLuong = soLuong;
            DonGia = sanPham.Gia;
            ThanhTien = sanPham.Gia * soLuong;
            SanPham = sanPham;
        }

        /// <summary>
        /// Constructor đầy đủ tham số
        /// </summary>
        public ChiTietHoaDon(string maHD, string maSP, int soLuong, double donGia)
        {
            MaHD = maHD;
            MaSP = maSP;
            SoLuong = soLuong;
            DonGia = donGia;
            ThanhTien = donGia * soLuong;
            SanPham = new SanPham();
        }

        /// <summary>
        /// Hàm tính thành tiền (method for compatibility)
        /// </summary>
        public double TinhThanhTien()
        {
            return DonGia * SoLuong;
        }
    }
}

