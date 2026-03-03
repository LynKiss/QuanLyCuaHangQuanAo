using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class TaiKhoan: Quan ly tai khoan dang nhap he thong
    /// Su dung cho chuc nang dang nhap va phan quyen
    /// </summary>
    public class TaiKhoan
    {
        // Thuoc tinh tai khoan
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }  // Đã được mã hóa MD5
        public string VaiTro { get; set; }   // "Admin" hoac "NhanVien"
        public string HoTen { get; set; }     // Họ tên người dùng
        public DateTime NgayTao { get; set; } // Ngày tạo tài khoản

        /// <summary>
        /// Constructor khong tham so
        /// </summary>
        public TaiKhoan()
        {
            TenDangNhap = "";
            MatKhau = "";
            VaiTro = "NhanVien";
            HoTen = "";
            NgayTao = DateTime.Now;
        }

        /// <summary>
        /// Constructor co tham so
        /// </summary>
        public TaiKhoan(string tenDangNhap, string matKhau, string vaiTro)
        {
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            VaiTro = vaiTro;
            HoTen = "";
            NgayTao = DateTime.Now;
        }

        /// <summary>
        /// Constructor đầy đủ
        /// </summary>
        public TaiKhoan(string tenDangNhap, string matKhau, string vaiTro, string hoTen)
        {
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            VaiTro = vaiTro;
            HoTen = hoTen;
            NgayTao = DateTime.Now;
        }

        /// <summary>
        /// Ham nhap thong tin tai khoan tu ban phim
        /// </summary>
        public void Nhap()
        {
            Console.Write("Nhap ten dang nhap: ");
            TenDangNhap = Console.ReadLine();

            Console.Write("Nhap mat khau: ");
            MatKhau = Console.ReadLine();

            // Ma hoa mat khau
            MatKhau = SecurityHelper.MaHoaMD5(MatKhau);

            // Chon vai tro
            Console.WriteLine("Chon vai tro (1: Admin, 2: NhanVien): ");
            int chon;
            if (int.TryParse(Console.ReadLine(), out chon))
            {
                if (chon == 1)
                    VaiTro = "Admin";
                else
                    VaiTro = "NhanVien";
            }
            else
            {
                VaiTro = "NhanVien";
            }
            
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
        }

        /// <summary>
        /// Ham xuat thong tin tai khoan ra man hinh
        /// </summary>
        public void Xuat()
        {
            string vaiTroIcon = VaiTro == "Admin" ? "👑" : "👤";
            Console.WriteLine("|{0,-20}|{1,-15}|{2,-25}|{3,-20}|", 
                TenDangNhap, VaiTro, HoTen, NgayTao.ToString("dd/MM/yyyy"));
        }

        /// <summary>
        /// Ham hien tieu de bang tai khoan
        /// </summary>
        public static void HienTieuDe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                new string('-', 20), new string('-', 15), new string('-', 25), new string('-', 20));
            Console.WriteLine("|{0,-20}|{1,-15}|{2,-25}|{3,-20}|", 
                "Ten dang nhap", "Vai tro", "Ho ten", "Ngay tao");
            Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                new string('-', 20), new string('-', 15), new string('-', 25), new string('-', 20));
        }

        /// <summary>
        /// Ham hien duong ke cuoi bang
        /// </summary>
        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+", 
                new string('-', 20), new string('-', 15), new string('-', 25), new string('-', 20));
        }

        /// <summary>
        /// Ham kiem tra co phai admin hay khong
        /// </summary>
        public bool LaAdmin()
        {
            return VaiTro == "Admin";
        }

        /// <summary>
        /// Chuyen doi thanh chuoi luu vao file
        /// </summary>
        public string ToStringLuu()
        {
            return TenDangNhap + "|" + MatKhau + "|" + VaiTro + "|" + HoTen + "|" + NgayTao.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// Parse chuoi tu file thanh doi tuong TaiKhoan
        /// </summary>
        public static TaiKhoan Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 4)
            {
                TaiKhoan tk = new TaiKhoan(parts[0], parts[1], parts[2]);
                if (parts.Length >= 4) tk.HoTen = parts[3];
                if (parts.Length >= 5) 
                {
                    DateTime ngay;
                    if (DateTime.TryParse(parts[4], out ngay))
                        tk.NgayTao = ngay;
                }
                return tk;
            }
            return new TaiKhoan();
        }
    }
}

