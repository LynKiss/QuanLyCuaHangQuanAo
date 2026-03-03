using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class NhanVien: Quan ly thong tin nhan vien
    /// </summary>
    public class NhanVien
    {
        // Thuoc tinh nhan vien
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string SDT { get; set; }
        public string ChucVu { get; set; }

        /// <summary>
        /// Constructor khong tham so
        /// </summary>
        public NhanVien()
        {
            MaNV = "";
            TenNV = "";
            SDT = "";
            ChucVu = "";
        }

        /// <summary>
        /// Constructor co tham so
        /// </summary>
        public NhanVien(string maNV, string tenNV, string sDT, string chucVu)
        {
            MaNV = maNV;
            TenNV = tenNV;
            SDT = sDT;
            ChucVu = chucVu;
        }

        /// <summary>
        /// Ham nhap thong tin nhan vien tu ban phim
        /// </summary>
        public void Nhap()
        {
            Console.Write("Nhap ma nhan vien: ");
            MaNV = Console.ReadLine();

            Console.Write("Nhap ten nhan vien: ");
            TenNV = Console.ReadLine();

            Console.Write("Nhap so dien thoai: ");
            SDT = Console.ReadLine();

            Console.Write("Nhap chuc vu: ");
            ChucVu = Console.ReadLine();
        }

        /// <summary>
        /// Ham xuat thong tin nhan vien ra man hinh
        /// </summary>
        public void Xuat()
        {
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-15}|{3,-15}|", MaNV, TenNV, SDT, ChucVu);
        }

        /// <summary>
        /// Ham hien tieu de bang nhan vien
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+", new string('-', 10), new string('-', 20), new string('-', 15), new string('-', 15));
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-15}|{3,-15}|", "Ma NV", "Ten NV", "SDT", "Chuc vu");
            Console.WriteLine("+{0}+{1}+{2}+{3}+", new string('-', 10), new string('-', 20), new string('-', 15), new string('-', 15));
        }

        /// <summary>
        /// Ham hien duong ke cuoi bang
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+", new string('-', 10), new string('-', 20), new string('-', 15), new string('-', 15));
        }

        /// <summary>
        /// Chuyen doi thanh chuoi luu vao file
        /// </summary>
        public string ToStringLuu()
        {
            return MaNV + "|" + TenNV + "|" + SDT + "|" + ChucVu;
        }

        /// <summary>
        /// Parse chuoi tu file thanh doi tuong NhanVien
        /// </summary>
        public static NhanVien Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 4)
            {
                return new NhanVien(parts[0], parts[1], parts[2], parts[3]);
            }
            return new NhanVien();
        }
    }
}

