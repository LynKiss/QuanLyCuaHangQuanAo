 using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class LuuTru: Xử lý lưu trữ dữ liệu ra file .txt và đọc dữ liệu khi mở chương trình
    /// </summary>
    public class LuuTru
    {
        // Đường dẫn thư mục lưu dữ liệu
        private string thuMucDuLieu = "Data";
        
        // Đường dẫn file
        private string fileSanPham = "Data/sanpham.txt";
        private string fileKhachHang = "Data/khachhang.txt";
        private string fileHoaDon = "Data/hoadon.txt";
        private string fileTaiKhoan = "Data/taikhoan.txt";
        private string fileKhuyenMai = "Data/khuyenmai.txt";
        private string fileNhanVien = "Data/nhanvien.txt";

        /// <summary>
        /// Constructor: Tạo thư mục lưu dữ liệu nếu chưa tồn tại
        /// </summary>
        public LuuTru()
        {
            // Tạo thư mục Data nếu chưa tồn tại
            if (!Directory.Exists(thuMucDuLieu))
            {
                Directory.CreateDirectory(thuMucDuLieu);
            }
        }

        #region Lưu trữ sản phẩm

        /// <summary>
        /// Lưu danh sách sản phẩm ra file .txt
        /// </summary>
        public void LuuSanPham(List<SanPham> dsSanPham)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileSanPham))
                {
                    foreach (SanPham sp in dsSanPham)
                    {
                        sw.WriteLine(sp.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu sản phẩm: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách sản phẩm từ file .txt
        /// </summary>
        public List<SanPham> DocSanPham()
        {
            List<SanPham> dsSanPham = new List<SanPham>();
            
            try
            {
                if (File.Exists(fileSanPham))
                {
                    using (StreamReader sr = new StreamReader(fileSanPham))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsSanPham.Add(SanPham.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc sản phẩm: {ex.Message}");
            }
            
            return dsSanPham;
        }

        #endregion

        #region Lưu trữ khách hàng

        /// <summary>
        /// Lưu danh sách khách hàng ra file .txt
        /// </summary>
        public void LuuKhachHang(List<KhachHang> dsKhachHang)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileKhachHang))
                {
                    foreach (KhachHang kh in dsKhachHang)
                    {
                        sw.WriteLine(kh.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu khách hàng: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách khách hàng từ file .txt
        /// </summary>
        public List<KhachHang> DocKhachHang()
        {
            List<KhachHang> dsKhachHang = new List<KhachHang>();
            
            try
            {
                if (File.Exists(fileKhachHang))
                {
                    using (StreamReader sr = new StreamReader(fileKhachHang))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsKhachHang.Add(KhachHang.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc khách hàng: {ex.Message}");
            }
            
            return dsKhachHang;
        }

        #endregion

        #region Lưu trữ hóa đơn

        /// <summary>
        /// Lưu danh sách hóa đơn ra file .txt
        /// </summary>
        public void LuuHoaDon(List<HoaDon> dsHoaDon)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileHoaDon))
                {
                    foreach (HoaDon hd in dsHoaDon)
                    {
                        // Lưu thông tin hóa đơn: MaHD|TenKH|TongTien|NgayLap
                        sw.WriteLine($"HD:{hd.MaHD}|{hd.TenKH}|{hd.TongTien}|{hd.NgayLap:yyyy-MM-dd}");
                        
                        // Lưu chi tiết sản phẩm trong hóa đơn
                        if (hd.DanhSachChiTiet != null)
                        {
                            foreach (ChiTietHoaDon ct in hd.DanhSachChiTiet)
                            {
                                // MaSP|SoLuong|Gia
                                sw.WriteLine($"CT:{ct.MaSP}|{ct.SoLuong}|{ct.DonGia}");
                            }
                        }
                        
                        // Đánh dấu kết thúc hóa đơn
                        sw.WriteLine("END");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu hóa đơn: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách hóa đơn từ file .txt
        /// </summary>
        public List<HoaDon> DocHoaDon(List<SanPham> dsSanPham)
        {
            List<HoaDon> dsHoaDon = new List<HoaDon>();
            
            try
            {
                if (File.Exists(fileHoaDon))
                {
                    using (StreamReader sr = new StreamReader(fileHoaDon))
                    {
                        string line;
                        HoaDon hd = null;
                        
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (line.StartsWith("HD:"))
                            {
                                // Bắt đầu hóa đơn mới
                                string[] parts = line.Substring(3).Split('|');
                                if (parts.Length >= 3)
                                {
                                    hd = new HoaDon(parts[0], parts[1]);
                                    hd.TongTien = double.Parse(parts[2]);
                                    if (parts.Length >= 4)
                                        hd.NgayLap = DateTime.Parse(parts[3]);
                                }
                            }
                            else if (line.StartsWith("CT:"))
                            {
                                // Chi tiết hóa đơn
                                if (hd != null)
                                {
                                    string[] parts = line.Substring(3).Split('|');
                                    if (parts.Length == 3)
                                    {
                                        string maSP = parts[0];
                                        int soLuong = int.Parse(parts[1]);
                                        double gia = double.Parse(parts[2]);
                                        
                                        // Tìm sản phẩm trong danh sách
                                        SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == maSP);
                                        if (sp != null)
                                        {
                                            ChiTietHoaDon ct = new ChiTietHoaDon(sp, soLuong);
                                            hd.DanhSachChiTiet.Add(ct);
                                        }
                                    }
                                }
                            }
                            else if (line == "END")
                            {
                                // Kết thúc hóa đơn
                                if (hd != null)
                                {
                                    dsHoaDon.Add(hd);
                                    hd = null;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc hóa đơn: {ex.Message}");
            }
            
            return dsHoaDon;
        }

        #endregion

        #region Lưu trữ tài khoản

        /// <summary>
        /// Lưu danh sách tài khoản ra file .txt
        /// </summary>
        public void LuuTaiKhoan(List<TaiKhoan> dsTaiKhoan)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileTaiKhoan))
                {
                    foreach (TaiKhoan tk in dsTaiKhoan)
                    {
                        sw.WriteLine(tk.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu tài khoản: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách tài khoản từ file .txt
        /// </summary>
        public List<TaiKhoan> DocTaiKhoan()
        {
            List<TaiKhoan> dsTaiKhoan = new List<TaiKhoan>();
            
            try
            {
                if (File.Exists(fileTaiKhoan))
                {
                    using (StreamReader sr = new StreamReader(fileTaiKhoan))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsTaiKhoan.Add(TaiKhoan.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc tài khoản: {ex.Message}");
            }
            
            return dsTaiKhoan;
        }

        #endregion

        #region Lưu trữ khuyến mãi

        /// <summary>
        /// Lưu danh sách khuyến mãi ra file .txt
        /// </summary>
        public void LuuKhuyenMai(List<KhuyenMai> dsKhuyenMai)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileKhuyenMai))
                {
                    foreach (KhuyenMai km in dsKhuyenMai)
                    {
                        sw.WriteLine(km.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu khuyến mãi: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách khuyến mãi từ file .txt
        /// </summary>
        public List<KhuyenMai> DocKhuyenMai()
        {
            List<KhuyenMai> dsKhuyenMai = new List<KhuyenMai>();
            
            try
            {
                if (File.Exists(fileKhuyenMai))
                {
                    using (StreamReader sr = new StreamReader(fileKhuyenMai))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsKhuyenMai.Add(KhuyenMai.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc khuyến mãi: {ex.Message}");
            }
            
            return dsKhuyenMai;
        }

        #endregion

        #region Lưu trữ nhân viên

        /// <summary>
        /// Lưu danh sách nhân viên ra file .txt
        /// </summary>
        public void LuuNhanVien(List<NhanVien> dsNhanVien)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(fileNhanVien))
                {
                    foreach (NhanVien nv in dsNhanVien)
                    {
                        sw.WriteLine(nv.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu nhân viên: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách nhân viên từ file .txt
        /// </summary>
        public List<NhanVien> DocNhanVien()
        {
            List<NhanVien> dsNhanVien = new List<NhanVien>();
            
            try
            {
                if (File.Exists(fileNhanVien))
                {
                    using (StreamReader sr = new StreamReader(fileNhanVien))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsNhanVien.Add(NhanVien.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc nhân viên: {ex.Message}");
            }
            
            return dsNhanVien;
        }

        #endregion

        #region Lưu trữ nhà cung cấp

        /// <summary>
        /// Lưu danh sách nhà cung cấp ra file .txt
        /// </summary>
        public void LuuNhaCungCap(List<NhaCungCap> dsNhaCungCap)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("Data/nhacungcap.txt"))
                {
                    foreach (NhaCungCap ncc in dsNhaCungCap)
                    {
                        sw.WriteLine(ncc.ToStringLuu());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu nhà cung cấp: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách nhà cung cấp từ file .txt
        /// </summary>
        public List<NhaCungCap> DocNhaCungCap()
        {
            List<NhaCungCap> dsNhaCungCap = new List<NhaCungCap>();
            
            try
            {
                if (File.Exists("Data/nhacungcap.txt"))
                {
                    using (StreamReader sr = new StreamReader("Data/nhacungcap.txt"))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsNhaCungCap.Add(NhaCungCap.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc nhà cung cấp: {ex.Message}");
            }
            
            return dsNhaCungCap;
        }

        #endregion

        #region Lưu trữ danh mục

        /// <summary>
        /// Lưu danh sách danh mục ra file .txt
        /// </summary>
        public void LuuDanhMuc(List<DanhMuc> dsDanhMuc)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("Data/danhmuc.txt"))
                {
                    foreach (DanhMuc dm in dsDanhMuc)
                    {
                        sw.WriteLine(dm.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lưu danh mục: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc danh sách danh mục từ file .txt
        /// </summary>
        public List<DanhMuc> DocDanhMuc()
        {
            List<DanhMuc> dsDanhMuc = new List<DanhMuc>();
            
            try
            {
                if (File.Exists("Data/danhmuc.txt"))
                {
                    using (StreamReader sr = new StreamReader("Data/danhmuc.txt"))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dsDanhMuc.Add(DanhMuc.Parse(line));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc danh mục: {ex.Message}");
            }
            
            return dsDanhMuc;
        }

        #endregion

        /// <summary>
        /// Lưu tất cả dữ liệu
        /// </summary>
        public void LuuTatCa(XuLy xl)
        {
            Console.WriteLine("Đang lưu dữ liệu...");
            LuuSanPham(xl.dsSanPham);
            LuuKhachHang(xl.dsKhachHang);
            LuuHoaDon(xl.dsHoaDon);
            LuuTaiKhoan(xl.dsTaiKhoan);
            LuuKhuyenMai(xl.dsKhuyenMai);
            LuuNhanVien(xl.dsNhanVien);
            LuuNhaCungCap(xl.dsNhaCungCap);
            LuuDanhMuc(xl.dsDanhMuc);
            Console.WriteLine("Lưu dữ liệu hoàn tất!");
        }

        /// <summary>
        /// Đọc tất cả dữ liệu khi mở chương trình
        /// </summary>
        public void DocTatCa(XuLy xl)
        {
            Console.WriteLine("Đang đọc dữ liệu...");
            xl.dsSanPham = DocSanPham();
            xl.dsKhachHang = DocKhachHang();
            xl.dsHoaDon = DocHoaDon(xl.dsSanPham);
            xl.dsTaiKhoan = DocTaiKhoan();
            xl.dsKhuyenMai = DocKhuyenMai();
            xl.dsNhanVien = DocNhanVien();
            xl.dsNhaCungCap = DocNhaCungCap();
            xl.dsDanhMuc = DocDanhMuc();
            
            // Tạo tài khoản admin mặc định nếu chưa có
            if (xl.dsTaiKhoan.Count == 0)
            {
                TaiKhoan admin = new TaiKhoan("admin", SecurityHelper.MaHoaMD5("admin123"), "Admin", "Quản trị viên");
                xl.dsTaiKhoan.Add(admin);
                LuuTaiKhoan(xl.dsTaiKhoan);
                Console.WriteLine("Đã tạo tài khoản admin mặc định (admin/admin123)");
            }
            
            Console.WriteLine($"Đã đọc: {xl.dsSanPham.Count} sản phẩm, {xl.dsKhachHang.Count} khách hàng, {xl.dsHoaDon.Count} hóa đơn");
            Console.WriteLine($"         {xl.dsTaiKhoan.Count} tài khoản, {xl.dsKhuyenMai.Count} khuyến mãi, {xl.dsNhanVien.Count} nhân viên");
            Console.WriteLine($"         {xl.dsNhaCungCap.Count} NCC, {xl.dsDanhMuc.Count} danh mục");
        }
    }
}

