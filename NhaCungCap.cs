using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class NhaCungCap: Quản lý thông tin nhà cung cấp
    /// </summary>
    public class NhaCungCap
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }

        public NhaCungCap() { }

        public NhaCungCap(string maNCC, string tenNCC, string diaChi, string sdt, string email)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DiaChi = diaChi;
            SDT = sdt;
            Email = email;
        }

        /// <summary>
        /// Hiển thị tiêu đề
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine($"{"Mã NCC",-10} {"Tên nhà cung cấp",-25} {"Địa chỉ",-25} {"SĐT",-15} {"Email",-25}");
            Console.WriteLine(new string('-', 100));
        }

        /// <summary>
        /// Hiển thị nhà cung cấp
        /// </summary>
        public void Xuat()
        {
            Console.WriteLine($"{MaNCC,-10} {TenNCC,-25} {DiaChi,-25} {SDT,-15} {Email,-25}");
        }

        /// <summary>
        /// Hiển thị đường kẻ
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine(new string('-', 100));
        }

        /// <summary>
        /// Chuyển đổi sang string để lưu
        /// </summary>
        public string ToStringLuu()
        {
            return $"{MaNCC}|{TenNCC}|{DiaChi}|{SDT}|{Email}";
        }

        /// <summary>
        /// Parse từ string
        /// </summary>
        public static NhaCungCap Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 5)
            {
                return new NhaCungCap(parts[0], parts[1], parts[2], parts[3], parts[4]);
            }
            return null;
        }

        public override string ToString()
        {
            return $"{MaNCC} - {TenNCC}";
        }
    }
}
