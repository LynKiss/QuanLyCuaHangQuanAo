using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class DanhMuc: Quản lý danh mục sản phẩm
    /// </summary>
    public class DanhMuc
    {
        public string MaDM { get; set; }
        public string TenDM { get; set; }
        public string MoTa { get; set; }

        // Danh sách danh mục mặc định
        private static readonly string[] dsDanhMucMacDinh = { "Áo", "Quần", "Váy", "Áo khoác", "Phụ kiện", "Khác" };

        public DanhMuc() { }

        public DanhMuc(string maDM, string tenDM, string moTa = "")
        {
            MaDM = maDM;
            TenDM = tenDM;
            MoTa = moTa;
        }

        /// <summary>
        /// Lấy danh sách danh mục mặc định
        /// </summary>
        public static List<DanhMuc> GetDanhMucMacDinh()
        {
            List<DanhMuc> ds = new List<DanhMuc>();
            for (int i = 0; i < dsDanhMucMacDinh.Length; i++)
            {
                ds.Add(new DanhMuc((i + 1).ToString(), dsDanhMucMacDinh[i], "Danh mục " + dsDanhMucMacDinh[i]));
            }
            return ds;
        }

        /// <summary>
        /// Hiển thị danh sách danh mục để chọn
        /// </summary>
        public static void HienThiDanhSachChon()
        {
            Console.WriteLine();
            Console.WriteLine("  ╔═══════════════════════════════════════╗");
            Console.WriteLine("  ║         DANH SÁCH DANH MỤC            ║");
            Console.WriteLine("  ╠═══════════════════════════════════════╣");
            for (int i = 0; i < dsDanhMucMacDinh.Length; i++)
            {
                Console.WriteLine($"  ║  {i + 1}. {dsDanhMucMacDinh[i].PadRight(35)}║");
            }
            Console.WriteLine("  ╚═══════════════════════════════════════╝");
        }

        /// <summary>
        /// Lấy tên danh mục theo mã
        /// </summary>
        public static string GetTenDanhMuc(int maDM)
        {
            if (maDM >= 1 && maDM <= dsDanhMucMacDinh.Length)
            {
                return dsDanhMucMacDinh[maDM - 1];
            }
            return dsDanhMucMacDinh[dsDanhMucMacDinh.Length - 1];
        }

        /// <summary>
        /// Hiển thị tiêu đề
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine($"{"Mã DM",-8} {"Tên danh mục",-25} {"Mô tả",-30}");
            Console.WriteLine(new string('-', 65));
        }

        /// <summary>
        /// Hiển thị danh mục
        /// </summary>
        public void Xuat()
        {
            Console.WriteLine($"{MaDM,-8} {TenDM,-25} {MoTa,-30}");
        }

        /// <summary>
        /// Hiển thị đường kẻ
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine(new string('-', 65));
        }

        public override string ToString()
        {
            return $"{MaDM}|{TenDM}|{MoTa}";
        }

        /// <summary>
        /// Parse từ string
        /// </summary>
        public static DanhMuc Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 2)
            {
                return new DanhMuc(parts[0], parts[1], parts.Length > 2 ? parts[2] : "");
            }
            return null;
        }
    }
}
