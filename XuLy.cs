using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class XuLy: Xuat nhap xu ly cac chuc nang quan ly
    /// </summary>
    public class XuLy
    {
        // Cac danh sach luu tru du lieu
        public List<SanPham> dsSanPham = new List<SanPham>();
        public List<KhachHang> dsKhachHang = new List<KhachHang>();
        public List<NhanVien> dsNhanVien = new List<NhanVien>();
        public List<HoaDon> dsHoaDon = new List<HoaDon>();
        public List<TaiKhoan> dsTaiKhoan = new List<TaiKhoan>();
        public List<KhuyenMai> dsKhuyenMai = new List<KhuyenMai>();
        public List<NhaCungCap> dsNhaCungCap = new List<NhaCungCap>();
        public List<DanhMuc> dsDanhMuc = new List<DanhMuc>();

        // Tai khoan dang nhap hien tai
        public TaiKhoan taiKhoanHienTai = null;

        // Mau sac cho console
        private const string MauTieuDe = "\x1B[1;36m";
        private const string MauNhap = "\x1B[1;33m";
        private const string MauThanhCong = "\x1B[1;32m";
        private const string MauLoi = "\x1B[1;31m";
        private const string MauReset = "\x1B[0m";

        // Constructor
        public XuLy()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
        }

        #region DangNhapDangKy

        public bool HienMenuDangNhap()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      ĐĂNG NHẬP HỆ THỐNG                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Validate tên đăng nhập không được để trống
            string tenDangNhap;
            do
            {
                Console.Write(MauNhap + "  ► Tên đăng nhập: " + MauReset);
                tenDangNhap = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    Console.WriteLine(MauLoi + "  ✖ Tên đăng nhập không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(tenDangNhap));

            // Validate mật khẩu không được để trống
            string matKhau;
            do
            {
                Console.Write(MauNhap + "  ► Mật khẩu: " + MauReset);
                matKhau = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    Console.WriteLine(MauLoi + "  ✖ Mật khẩu không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(matKhau));

            string matKhauMaHoa = SecurityHelper.MaHoaMD5(matKhau);

            taiKhoanHienTai = dsTaiKhoan.FirstOrDefault(
                tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhauMaHoa);

            if (taiKhoanHienTai != null)
            {
                Console.WriteLine();
                Console.WriteLine(MauThanhCong + "  ✓ Đăng nhập thành công! Xin chào " + taiKhoanHienTai.HoTen + MauReset);
                LogHelper.GhiLog("Đăng nhập hệ thống", taiKhoanHienTai.TenDangNhap);
                return true;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine(MauLoi + "  ✖ Tên đăng nhập hoặc mật khẩu không đúng!" + MauReset);
                return false;
            }
        }

        public void DangKy()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      ĐĂNG KÝ TÀI KHOẢN MỚI             ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Validate tên đăng nhập không trống và không trùng
            string tenDangNhap;
            bool trungTen;
            do
            {
                Console.Write(MauNhap + "  ► Tên đăng nhập: " + MauReset);
                tenDangNhap = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    Console.WriteLine(MauLoi + "  ✖ Tên đăng nhập không được để trống!" + MauReset);
                    trungTen = true;
                }
                else
                {
                    trungTen = dsTaiKhoan.Any(tk => tk.TenDangNhap == tenDangNhap);
                    if (trungTen)
                    {
                        Console.WriteLine(MauLoi + "  ✖ Tên đăng nhập đã tồn tại!" + MauReset);
                    }
                }
            } while (string.IsNullOrWhiteSpace(tenDangNhap) || trungTen);

            // Validate mật khẩu không trống và >= 6 ký tự
            string matKhau;
            do
            {
                Console.Write(MauNhap + "  ► Mật khẩu (tối thiểu 6 ký tự): " + MauReset);
                matKhau = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    Console.WriteLine(MauLoi + "  ✖ Mật khẩu không được để trống!" + MauReset);
                }
                else if (matKhau.Length < 6)
                {
                    Console.WriteLine(MauLoi + "  ✖ Mật khẩu phải có ít nhất 6 ký tự!" + MauReset);
                    matKhau = null;
                }
            } while (string.IsNullOrWhiteSpace(matKhau));

            // Validate họ tên không trống
            string hoTen;
            do
            {
                Console.Write(MauNhap + "  ► Họ tên: " + MauReset);
                hoTen = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(hoTen))
                {
                    Console.WriteLine(MauLoi + "  ✖ Họ tên không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(hoTen));

            // Validate vai trò phải là 1 hoặc 2
            int chonVaiTro;
            do
            {
                Console.WriteLine(MauNhap + "  ► Chọn vai trò (1: Admin, 2: Nhân viên): " + MauReset);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out chonVaiTro) || (chonVaiTro != 1 && chonVaiTro != 2))
                {
                    Console.WriteLine(MauLoi + "  ✖ Vui lòng nhập 1 hoặc 2!" + MauReset);
                    chonVaiTro = 0;
                }
            } while (chonVaiTro != 1 && chonVaiTro != 2);

            string vaiTro = chonVaiTro == 1 ? "Admin" : "NhanVien";

            TaiKhoan tk = new TaiKhoan(tenDangNhap, SecurityHelper.MaHoaMD5(matKhau), vaiTro, hoTen);
            dsTaiKhoan.Add(tk);

            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Đăng ký thành công!" + MauReset);
            LogHelper.GhiLog("Đăng ký tài khoản: " + tenDangNhap, tenDangNhap);

            Console.WriteLine();
            Console.WriteLine("  Nhấn Enter để tiếp tục...");
            Console.ReadLine();
        }

        public void DangXuat()
        {
            if (taiKhoanHienTai != null)
            {
                LogHelper.GhiLog("Đăng xuất khỏi hệ thống", taiKhoanHienTai.TenDangNhap);
            }
            taiKhoanHienTai = null;
            Console.WriteLine(MauThanhCong + "  ✓ Đã đăng xuất khỏi hệ thống!" + MauReset);
        }

        public bool LaAdmin()
        {
            return taiKhoanHienTai != null && taiKhoanHienTai.LaAdmin();
        }

        #endregion

        #region QuanLySanPham

        public void ThemSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       THÊM SẢN PHẨM MỚI                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Validate mã sản phẩm không trống và không trùng
            string maSP;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Nhập mã sản phẩm: " + MauReset);
                maSP = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(maSP))
                {
                    Console.WriteLine(MauLoi + "  ✖ Mã sản phẩm không được để trống!" + MauReset);
                    trungMa = true;
                }
                else
                {
                    trungMa = dsSanPham.Any(sp => sp.MaSP == maSP);
                    if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(maSP) || trungMa);

            SanPham sp = new SanPham();
            sp.MaSP = maSP;

            // Validate tên sản phẩm không trống
            do
            {
                Console.Write(MauNhap + "  ► Nhập tên sản phẩm: " + MauReset);
                sp.TenSP = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(sp.TenSP))
                {
                    Console.WriteLine(MauLoi + "  ✖ Tên sản phẩm không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(sp.TenSP));

            // Hiển thị danh mục và validate
            DanhMuc.HienThiDanhSachChon();
            int chonDM;
            do
            {
                Console.Write(MauNhap + "  ► Chọn danh mục (1-6): " + MauReset);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out chonDM) || chonDM < 1 || chonDM > 6)
                {
                    Console.WriteLine(MauLoi + "  ✖ Vui lòng nhập số từ 1 đến 6!" + MauReset);
                    chonDM = 0;
                }
            } while (chonDM < 1 || chonDM > 6);
            sp.DanhMuc = DanhMuc.GetTenDanhMuc(chonDM);

            // Validate size không trống
            do
            {
                Console.Write(MauNhap + "  ► Nhập size: " + MauReset);
                sp.Size = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(sp.Size))
                {
                    Console.WriteLine(MauLoi + "  ✖ Size không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(sp.Size));

            // Validate màu sắc không trống
            do
            {
                Console.Write(MauNhap + "  ► Nhập màu sắc: " + MauReset);
                sp.MauSac = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(sp.MauSac))
                {
                    Console.WriteLine(MauLoi + "  ✖ Màu sắc không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(sp.MauSac));

            // Validate giá phải > 0
            double gia;
            do
            {
                Console.Write(MauNhap + "  ► Nhập giá: " + MauReset);
                string input = Console.ReadLine();
                if (!double.TryParse(input, out gia) || gia <= 0)
                {
                    Console.WriteLine(MauLoi + "  ✖ Giá phải là số dương!" + MauReset);
                }
            } while (gia <= 0);
            sp.Gia = gia;

            // Validate số lượng phải >= 0
            int soLuong;
            do
            {
                Console.Write(MauNhap + "  ► Nhập số lượng: " + MauReset);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out soLuong) || soLuong < 0)
                {
                    Console.WriteLine(MauLoi + "  ✖ Số lượng phải là số nguyên không âm!" + MauReset);
                }
            } while (soLuong < 0);
            sp.SoLuong = soLuong;

            dsSanPham.Add(sp);
            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Thêm sản phẩm thành công!" + MauReset);
        }

        public void HienThiSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║     DANH SÁCH SẢN PHẨM                 ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsSanPham.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            SanPham.HienTieuDe();
            foreach (var sp in dsSanPham) sp.Xuat();
            SanPham.HienDuongKe();
            Console.WriteLine(MauThanhCong + "  ✓ Tổng: " + dsSanPham.Count + " sản phẩm" + MauReset);
        }

        public void SuaSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       SỬA THÔNG TIN SẢN PHẨM           ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Hien thi danh sach truoc
            Console.WriteLine(MauTieuDe + "  Danh sách sản phẩm hiện có:" + MauReset);
            HienThiSanPham();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Nhập mã sản phẩm cần sửa: " + MauReset);
            string maSP = Console.ReadLine();

            SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == maSP);
            if (sp == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "  Thông tin hiện tại:" + MauReset);
            sp.Xuat();

            Console.WriteLine();
            Console.WriteLine(MauNhap + "  Nhập thông tin mới (để trống nếu không sửa):" + MauReset);

            Console.Write(MauNhap + "  ► Tên: " + MauReset);
            string tenSP = Console.ReadLine();
            if (!string.IsNullOrEmpty(tenSP)) sp.TenSP = tenSP;

            Console.Write(MauNhap + "  ► Size: " + MauReset);
            string size = Console.ReadLine();
            if (!string.IsNullOrEmpty(size)) sp.Size = size;

            Console.Write(MauNhap + "  ► Màu: " + MauReset);
            string mau = Console.ReadLine();
            if (!string.IsNullOrEmpty(mau)) sp.MauSac = mau;

            Console.Write(MauNhap + "  ► Giá: " + MauReset);
            string giaStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(giaStr))
            {
                double gia;
                if (double.TryParse(giaStr, out gia) && gia > 0) sp.Gia = gia;
            }

            Console.Write(MauNhap + "  ► Số lượng: " + MauReset);
            string slStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(slStr))
            {
                int sl;
                if (int.TryParse(slStr, out sl) && sl >= 0) sp.SoLuong = sl;
            }

            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Sửa thành công!" + MauReset);
        }

        public void XoaSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║        XÓA SẢN PHẨM                    ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiSanPham();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Nhập mã cần xóa: " + MauReset);
            string maSP = Console.ReadLine();

            SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == maSP);
            if (sp == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            dsSanPham.Remove(sp);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        public void TimKiemSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       TÌM KIẾM SẢN PHẨM                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.WriteLine("  1. Tìm theo tên");
            Console.WriteLine("  2. Tìm theo mã");
            Console.WriteLine("  3. Tìm theo giá");
            Console.WriteLine("  4. Tìm theo màu");
            Console.Write(MauNhap + "  Chọn: " + MauReset);
            int chon = int.Parse(Console.ReadLine());

            List<SanPham> ketQua = new List<SanPham>();

            switch (chon)
            {
                case 1:
                    Console.Write(MauNhap + "  ► Tên: " + MauReset);
                    ketQua = dsSanPham.Where(sp => sp.TenSP.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 2:
                    Console.Write(MauNhap + "  ► Mã: " + MauReset);
                    ketQua = dsSanPham.Where(sp => sp.MaSP.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 3:
                    Console.Write(MauNhap + "  ► Giá tối đa: " + MauReset);
                    double giaMax = double.Parse(Console.ReadLine());
                    ketQua = dsSanPham.Where(sp => sp.Gia <= giaMax).ToList();
                    break;
                case 4:
                    Console.Write(MauNhap + "  ► Màu: " + MauReset);
                    ketQua = dsSanPham.Where(sp => sp.MauSac.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
            }

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine(MauThanhCong + "  ✓ Kết quả: " + ketQua.Count + " sản phẩm" + MauReset);
            SanPham.HienTieuDe();
            foreach (var sp in ketQua) sp.Xuat();
            SanPham.HienDuongKe();
        }

        public void SapXepSanPhamTheoGia()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       SẮP XẾP SẢN PHẨM                 ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.WriteLine("  1. Giá tăng");
            Console.WriteLine("  2. Giá giảm");
            Console.WriteLine("  3. Tên A-Z");
            Console.WriteLine("  4. Tên Z-A");
            Console.WriteLine("  5. Số lượng tăng");
            Console.WriteLine("  6. Số lượng giảm");
            Console.Write(MauNhap + "  Chọn: " + MauReset);
            int chon = int.Parse(Console.ReadLine());

            List<SanPham> dsSapXep = dsSanPham.ToList();

            switch (chon)
            {
                case 1: dsSapXep = dsSanPham.OrderBy(sp => sp.Gia).ToList(); break;
                case 2: dsSapXep = dsSanPham.OrderByDescending(sp => sp.Gia).ToList(); break;
                case 3: dsSapXep = dsSanPham.OrderBy(sp => sp.TenSP).ToList(); break;
                case 4: dsSapXep = dsSanPham.OrderByDescending(sp => sp.TenSP).ToList(); break;
                case 5: dsSapXep = dsSanPham.OrderBy(sp => sp.SoLuong).ToList(); break;
                case 6: dsSapXep = dsSanPham.OrderByDescending(sp => sp.SoLuong).ToList(); break;
            }

            SanPham.HienTieuDe();
            foreach (var sp in dsSapXep) sp.Xuat();
            SanPham.HienDuongKe();
        }

        public void LocSanPham()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       LỌC SẢN PHẨM                     ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.WriteLine("  1. Lọc theo danh mục");
            Console.WriteLine("  2. Lọc theo size");
            Console.WriteLine("  3. Lọc tồn kho thấp");
            Console.Write(MauNhap + "  Chọn: " + MauReset);
            int chon = int.Parse(Console.ReadLine());

            List<SanPham> ketQua = new List<SanPham>();

            switch (chon)
            {
                case 1:
                    Console.Write(MauNhap + "  ► Danh mục: " + MauReset);
                    ketQua = dsSanPham.Where(sp => sp.DanhMuc.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 2:
                    Console.Write(MauNhap + "  ► Size: " + MauReset);
                    ketQua = dsSanPham.Where(sp => sp.Size.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 3:
                    ketQua = dsSanPham.Where(sp => sp.SoLuong < 5).ToList();
                    break;
            }

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            SanPham.HienTieuDe();
            foreach (var sp in ketQua) sp.Xuat();
            SanPham.HienDuongKe();
        }

        #endregion

        #region QuanLyKho

        public void CanhBaoTonKho()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      CẢNH BÁO TỒN KHO THẤP             ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            var dsTonKhoThap = dsSanPham.Where(sp => sp.SoLuong < 5).ToList();

            if (dsTonKhoThap.Count == 0)
            {
                Console.WriteLine(MauThanhCong + "  ✓ Tất cả đủ hàng!" + MauReset);
                return;
            }

            Console.WriteLine(MauLoi + "  ⚠️  CÓ " + dsTonKhoThap.Count + " SẢN PHẨM TỒN KHO THẤP:" + MauReset);
            SanPham.HienTieuDe();
            foreach (var sp in dsTonKhoThap) sp.Xuat();
            SanPham.HienDuongKe();
        }

        public void NhapKho()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║          NHẬP KHO                      ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiSanPham();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã sản phẩm: " + MauReset);
            string maSP = Console.ReadLine();

            SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == maSP);
            if (sp == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.Write(MauNhap + "  ► Số lượng thêm: " + MauReset);
            int soLuong = int.Parse(Console.ReadLine());

            sp.SoLuong += soLuong;
            Console.WriteLine(MauThanhCong + "  ✓ Nhập kho thành công! SL mới: " + sp.SoLuong + MauReset);
        }

        #endregion

        #region QuanLyKhachHang

        public void ThemKhachHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       THÊM KHÁCH HÀNG MỚI              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            string maKH;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Mã KH: " + MauReset);
                maKH = Console.ReadLine();
                trungMa = dsKhachHang.Any(kh => kh.MaKH == maKH);
                if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
            } while (trungMa);

            KhachHang kh = new KhachHang();
            kh.MaKH = maKH;
            Console.Write(MauNhap + "  ► Tên KH: " + MauReset);
            kh.TenKH = Console.ReadLine();
            Console.Write(MauNhap + "  ► SĐT: " + MauReset);
            kh.SDT = Console.ReadLine();

            dsKhachHang.Add(kh);
            Console.WriteLine(MauThanhCong + "  ✓ Thêm thành công!" + MauReset);
        }

        public void HienThiKhachHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║     DANH SÁCH KHÁCH HÀNG               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsKhachHang.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            KhachHang.HienTieuDe();
            foreach (var kh in dsKhachHang) kh.Xuat();
            KhachHang.HienDuongKe();
        }

        public void SuaKhachHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       SỬA THÔNG TIN KHÁCH HÀNG         ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiKhachHang();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã KH cần sửa: " + MauReset);
            string maKH = Console.ReadLine();

            KhachHang kh = dsKhachHang.FirstOrDefault(x => x.MaKH == maKH);
            if (kh == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine();
            kh.Xuat();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Tên mới: " + MauReset);
            string ten = Console.ReadLine();
            if (!string.IsNullOrEmpty(ten)) kh.TenKH = ten;

            Console.Write(MauNhap + "  ► SĐT mới: " + MauReset);
            string sdt = Console.ReadLine();
            if (!string.IsNullOrEmpty(sdt)) kh.SDT = sdt;

            Console.WriteLine(MauThanhCong + "  ✓ Sửa thành công!" + MauReset);
        }

        public void XoaKhachHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║        XÓA KHÁCH HÀNG                  ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiKhachHang();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã cần xóa: " + MauReset);
            string maKH = Console.ReadLine();

            KhachHang kh = dsKhachHang.FirstOrDefault(x => x.MaKH == maKH);
            if (kh == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            dsKhachHang.Remove(kh);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        public void TimKiemKhachHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       TÌM KIẾM KHÁCH HÀNG              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Tên cần tìm: " + MauReset);
            string tuKiem = Console.ReadLine();

            var ketQua = dsKhachHang.Where(kh => kh.TenKH.Contains(tuKiem, StringComparison.OrdinalIgnoreCase)).ToList();

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            KhachHang.HienTieuDe();
            foreach (var kh in ketQua) kh.Xuat();
            KhachHang.HienDuongKe();
        }

        public void XemLichSuMuaHang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║    LỊCH SỬ MUA HÀNG                    ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã KH: " + MauReset);
            string maKH = Console.ReadLine();

            KhachHang kh = dsKhachHang.FirstOrDefault(x => x.MaKH == maKH);
            if (kh == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            var hoaDon = dsHoaDon.Where(hd => hd.TenKH == kh.TenKH).ToList();

            if (hoaDon.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Chưa mua hàng!" + MauReset);
                return;
            }

            Console.WriteLine(MauThanhCong + "  ✓ Lịch sử:" + MauReset);
            foreach (var hd in hoaDon)
            {
                Console.WriteLine($"  - {hd.MaHD} | {hd.NgayLap:dd/MM/yyyy} | {hd.TongTien.ToString("N0")} VND");
            }
        }

        #endregion

        #region QuanLyNhanVien

        public void ThemNhanVien()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       THÊM NHÂN VIÊN MỚI               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            string maNV;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Mã NV: " + MauReset);
                maNV = Console.ReadLine();
                trungMa = dsNhanVien.Any(nv => nv.MaNV == maNV);
                if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
            } while (trungMa);

            NhanVien nv = new NhanVien();
            nv.MaNV = maNV;
            Console.Write(MauNhap + "  ► Tên NV: " + MauReset);
            nv.TenNV = Console.ReadLine();
            Console.Write(MauNhap + "  ► SĐT: " + MauReset);
            nv.SDT = Console.ReadLine();
            Console.WriteLine(MauNhap + "  ► Chức vụ (1-4): " + MauReset);
            int chonCV = int.Parse(Console.ReadLine());
            nv.ChucVu = chonCV == 1 ? "Quản lý" : (chonCV == 2 ? "Nhân viên bán hàng" : (chonCV == 3 ? "Nhân viên kho" : "Bảo vệ"));

            dsNhanVien.Add(nv);
            Console.WriteLine(MauThanhCong + "  ✓ Thêm thành công!" + MauReset);
        }

        public void HienThiNhanVien()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      DANH SÁCH NHÂN VIÊN               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsNhanVien.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            NhanVien.HienTieuDe();
            foreach (var nv in dsNhanVien) nv.Xuat();
            NhanVien.HienDuongKe();
        }

        public void SuaNhanVien()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       SỬA THÔNG TIN NHÂN VIÊN          ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiNhanVien();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã NV cần sửa: " + MauReset);
            string maNV = Console.ReadLine();

            NhanVien nv = dsNhanVien.FirstOrDefault(x => x.MaNV == maNV);
            if (nv == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine();
            nv.Xuat();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Tên mới: " + MauReset);
            string ten = Console.ReadLine();
            if (!string.IsNullOrEmpty(ten)) nv.TenNV = ten;

            Console.Write(MauNhap + "  ► SĐT mới: " + MauReset);
            string sdt = Console.ReadLine();
            if (!string.IsNullOrEmpty(sdt)) nv.SDT = sdt;

            Console.WriteLine(MauThanhCong + "  ✓ Sửa thành công!" + MauReset);
        }

        public void XoaNhanVien()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║         XÓA NHÂN VIÊN                  ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiNhanVien();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã cần xóa: " + MauReset);
            string maNV = Console.ReadLine();

            NhanVien nv = dsNhanVien.FirstOrDefault(x => x.MaNV == maNV);
            if (nv == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            dsNhanVien.Remove(nv);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        public void TimKiemNhanVien()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       TÌM KIẾM NHÂN VIÊN               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Tên cần tìm: " + MauReset);
            string tuKiem = Console.ReadLine();

            var ketQua = dsNhanVien.Where(nv => nv.TenNV.Contains(tuKiem, StringComparison.OrdinalIgnoreCase)).ToList();

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            NhanVien.HienTieuDe();
            foreach (var nv in ketQua) nv.Xuat();
            NhanVien.HienDuongKe();
        }

        #endregion

        #region QuanLyHoaDon

        public void TaoHoaDon()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║         TẠO HÓA ĐƠN MỚ                 ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            if (dsSanPham.Count == 0 || dsKhachHang.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Chưa có sản phẩm hoặc khách hàng!" + MauReset);
                return;
            }

            string maHD;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Mã hóa đơn: " + MauReset);
                maHD = Console.ReadLine();
                trungMa = dsHoaDon.Any(hd => hd.MaHD == maHD);
                if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
            } while (trungMa);

            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "  Danh sách khách hàng:" + MauReset);
            HienThiKhachHang();

            Console.Write(MauNhap + "  ► Mã KH: " + MauReset);
            string maKH = Console.ReadLine();
            KhachHang khChon = dsKhachHang.FirstOrDefault(x => x.MaKH == maKH);

            if (khChon == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy KH!" + MauReset);
                return;
            }

            Console.WriteLine(MauTieuDe + $"  Khách: {khChon.TenKH} | Loại: {khChon.LoaiKhach} | Giảm: {khChon.GetPhanTramGiam()}%" + MauReset);

            HoaDon hd = new HoaDon();
            hd.MaHD = maHD;
            hd.TenKH = khChon.TenKH;
            hd.NgayLap = DateTime.Now;
            hd.DanhSachChiTiet = new List<ChiTietHoaDon>();

            bool tiepTuc = true;
            while (tiepTuc)
            {
                Console.WriteLine();
                Console.WriteLine(MauTieuDe + "  Danh sách sản phẩm:" + MauReset);
                HienThiSanPham();

                Console.Write(MauNhap + "  ► Mã SP: " + MauReset);
                string maSP = Console.ReadLine();
                SanPham spChon = dsSanPham.FirstOrDefault(x => x.MaSP == maSP);

                if (spChon == null) { Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset); continue; }

                Console.Write(MauNhap + "  ► Số lượng: " + MauReset);
                int soLuong = int.Parse(Console.ReadLine());

                if (spChon.SoLuong < soLuong) { Console.WriteLine(MauLoi + "  ✖ Không đủ hàng!" + MauReset); continue; }

                // Tính giá với giảm giá VIP
                double giaBan = khChon.TinhGiaSauGiam(spChon.Gia);
                double thanhTien = soLuong * giaBan;

                ChiTietHoaDon cthd = new ChiTietHoaDon();
                cthd.MaHD = maHD;
                cthd.MaSP = maSP;
                cthd.SoLuong = soLuong;
                cthd.DonGia = giaBan;
                cthd.ThanhTien = thanhTien;

                hd.DanhSachChiTiet.Add(cthd);
                hd.TongTien += thanhTien;
                spChon.SoLuong -= soLuong;

                // Tích điểm
                khChon.TichDiem(thanhTien);
                khChon.ThemHoaDon(maHD);

                Console.WriteLine(MauThanhCong + "  ✓ Thêm! Thành tiền: " + thanhTien.ToString("N0") + " VND" + MauReset);

                Console.Write(MauNhap + "  ► Tiếp tục (C/K): " + MauReset);
                if (Console.ReadLine().ToUpper() != "C") tiepTuc = false;
            }

            dsHoaDon.Add(hd);
            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ TẠO HÓA ĐƠN THÀNH CÔNG!" + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Tổng tiền: " + hd.TongTien.ToString("N0") + " VND" + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Điểm tích lũy: " + khChon.DiemTichLuy + MauReset);
        }

        public void HienThiHoaDon()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       DANH SÁCH HÓA ĐƠN                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsHoaDon.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            foreach (var hd in dsHoaDon) { hd.Xuat(); Console.WriteLine(); }
            Console.WriteLine(MauThanhCong + "  ✓ Tổng: " + dsHoaDon.Count + " hóa đơn" + MauReset);
        }

        #endregion

        #region ThongKe

        public void ThongKeDoanhThu()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║        THỐNG KÊ DOANH THU              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            double tongDoanhThu = dsHoaDon.Sum(hd => hd.TongTien);
            Console.WriteLine(MauThanhCong + "  ╔════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauThanhCong + "  ║  TỔNG DOANH THU: " + tongDoanhThu.ToString("N0").PadLeft(15) + " VND  ║" + MauReset);
            Console.WriteLine(MauThanhCong + "  ╚════════════════════════════════════╝" + MauReset);
        }

        public void ThongKeDoanhThuTheoNgay()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║  THỐNG KÊ DOANH THU THEO NGÀY          ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Ngày (dd/MM/yyyy): " + MauReset);
            string ngayStr = Console.ReadLine();
            DateTime ngay;
            if (!DateTime.TryParseExact(ngayStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out ngay))
            {
                Console.WriteLine(MauLoi + "  ✖ Ngày không hợp lệ!" + MauReset);
                return;
            }

            var hdNgay = dsHoaDon.Where(hd => hd.NgayLap.Date == ngay.Date).ToList();
            double doanhThu = hdNgay.Sum(hd => hd.TongTien);

            Console.WriteLine(MauTieuDe + "  Ngày: " + ngay.ToString("dd/MM/yyyy") + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Số hóa đơn: " + hdNgay.Count + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Doanh thu: " + doanhThu.ToString("N0") + " VND" + MauReset);
        }

        public void ThongKeDoanhThuTheoThang()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║  THỐNG KÊ DOANH THU THEO THÁNG         ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Tháng (MM/yyyy): " + MauReset);
            string thangStr = Console.ReadLine();
            DateTime thang;
            if (!DateTime.TryParseExact(thangStr, "MM/yyyy", null, System.Globalization.DateTimeStyles.None, out thang))
            {
                Console.WriteLine(MauLoi + "  ✖ Tháng không hợp lệ!" + MauReset);
                return;
            }

            var hdThang = dsHoaDon.Where(hd => hd.NgayLap.Month == thang.Month && hd.NgayLap.Year == thang.Year).ToList();
            double doanhThu = hdThang.Sum(hd => hd.TongTien);

            Console.WriteLine(MauTieuDe + "  Tháng: " + thang.ToString("MM/yyyy") + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Số hóa đơn: " + hdThang.Count + MauReset);
            Console.WriteLine(MauThanhCong + "  ✓ Doanh thu: " + doanhThu.ToString("N0") + " VND" + MauReset);
        }

        public void SanPhamBanNhieuNhat()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║   SẢN PHẨM BÁN NHIỀU NHẤT              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            var dict = new Dictionary<string, int>();
            foreach (var hd in dsHoaDon)
            {
                foreach (var cthd in hd.DanhSachChiTiet)
                {
                    if (dict.ContainsKey(cthd.MaSP)) dict[cthd.MaSP] += cthd.SoLuong;
                    else dict[cthd.MaSP] = cthd.SoLuong;
                }
            }

            if (dict.Count == 0) { Console.WriteLine(MauLoi + "  ✖ Chưa bán gì!" + MauReset); return; }

            var maxSP = dict.OrderByDescending(x => x.Value).First();
            SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == maxSP.Key);
            if (sp != null)
            {
                Console.WriteLine(MauThanhCong + "  ╔════════════════════════════════════╗" + MauReset);
                Console.WriteLine(MauThanhCong + "  ║  SẢN PHẢM BÁN NHIỀU NHẤT:          ║" + MauReset);
                Console.WriteLine(MauThanhCong + "  ╚════════════════════════════════════╝" + MauReset);
                Console.WriteLine(MauNhap + "  ► Tên: " + MauReset + sp.TenSP);
                Console.WriteLine(MauNhap + "  ► SL bán: " + MauReset + MauThanhCong + maxSP.Value + MauReset);
            }
        }

        public void Top5SanPhamBanChay()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║     TOP 5 SẢN PHẨM BÁN CHẠY            ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            var dict = new Dictionary<string, int>();
            foreach (var hd in dsHoaDon)
            {
                foreach (var cthd in hd.DanhSachChiTiet)
                {
                    if (dict.ContainsKey(cthd.MaSP)) dict[cthd.MaSP] += cthd.SoLuong;
                    else dict[cthd.MaSP] = cthd.SoLuong;
                }
            }

            if (dict.Count == 0) { Console.WriteLine(MauLoi + "  ✖ Chưa bán gì!" + MauReset); return; }

            var top5 = dict.OrderByDescending(x => x.Value).Take(5).ToList();

            Console.WriteLine(MauThanhCong + "  ╔════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauThanhCong + "  ║     TOP 5 SẢN PHẨM BÁN CHẠY        ║" + MauReset);
            Console.WriteLine(MauThanhCong + "  ╚════════════════════════════════════╝" + MauReset);

            int stt = 1;
            foreach (var item in top5)
            {
                SanPham sp = dsSanPham.FirstOrDefault(x => x.MaSP == item.Key);
                if (sp != null) Console.WriteLine(MauNhap + $"  {stt}. {sp.TenSP} - {item.Value} sản phẩm" + MauReset);
                stt++;
            }
        }

        #endregion

        #region QuanLyKhuyenMai

        public void ThemKhuyenMai()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       THÊM KHUYẾN MÃI MỚI              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            KhuyenMai km = new KhuyenMai();
            Console.Write(MauNhap + "  ► Mã KM: " + MauReset);
            km.MaKM = Console.ReadLine();
            Console.Write(MauNhap + "  ► Tên CT: " + MauReset);
            km.TenKM = Console.ReadLine();
            Console.Write(MauNhap + "  ► % giảm: " + MauReset);
            km.PhanTramGiam = double.Parse(Console.ReadLine());
            Console.Write(MauNhap + "  ► Ngày bắt đầu (yyyy-MM-dd): " + MauReset);
            km.NgayBatDau = DateTime.Parse(Console.ReadLine());
            Console.Write(MauNhap + "  ► Ngày kết thúc (yyyy-MM-dd): " + MauReset);
            km.NgayKetThuc = DateTime.Parse(Console.ReadLine());

            dsKhuyenMai.Add(km);
            Console.WriteLine(MauThanhCong + "  ✓ Thêm thành công!" + MauReset);
        }

        public void HienThiKhuyenMai()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      DANH SÁCH KHUYẾN MÃI              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsKhuyenMai.Count == 0) { Console.WriteLine(MauLoi + "  ✖ Trống!" + MauReset); return; }

            KhuyenMai.HienTieuDe();
            foreach (var km in dsKhuyenMai) km.Xuat();
            KhuyenMai.HienDuongKe();
        }

        public void XoaKhuyenMai()
        {
            Console.WriteLine();
            HienThiKhuyenMai();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã cần xóa: " + MauReset);
            string maKM = Console.ReadLine();

            KhuyenMai km = dsKhuyenMai.FirstOrDefault(x => x.MaKM == maKM);
            if (km == null) { Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset); return; }

            dsKhuyenMai.Remove(km);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        #endregion

        #region QuanLyTaiKhoan

        public void HienThiTaiKhoan()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      DANH SÁCH TÀI KHOẢN               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsTaiKhoan.Count == 0) { Console.WriteLine(MauLoi + "  ✖ Trống!" + MauReset); return; }

            TaiKhoan.HienTieuDe();
            foreach (var tk in dsTaiKhoan) tk.Xuat();
            TaiKhoan.HienDuongKe();
        }

        public void DoiMatKhau()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║        ĐỔI MẬT KHẨU                    ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            if (taiKhoanHienTai == null) { Console.WriteLine(MauLoi + "  ✖ Chưa đăng nhập!" + MauReset); return; }

            Console.Write(MauNhap + "  ► Mật khẩu cũ: " + MauReset);
            string matKhauCu = Console.ReadLine();

            if (SecurityHelper.MaHoaMD5(matKhauCu) != taiKhoanHienTai.MatKhau)
            {
                Console.WriteLine(MauLoi + "  ✖ Mật khẩu cũ không đúng!" + MauReset);
                return;
            }

            Console.Write(MauNhap + "  ► Mật khẩu mới: " + MauReset);
            string matKhauMoi = Console.ReadLine();

            taiKhoanHienTai.MatKhau = SecurityHelper.MaHoaMD5(matKhauMoi);
            Console.WriteLine(MauThanhCong + "  ✓ Đổi mật khẩu thành công!" + MauReset);
        }

        public void XemNhatKy()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║        NHẬT KÝ HOẠT ĐỘNG               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            var logs = LogHelper.DocNhatKy();
            if (logs.Count == 0) { Console.WriteLine(MauLoi + "  ✖ Chưa có hoạt động nào!" + MauReset); return; }

            foreach (var log in logs)
            {
                Console.WriteLine(log);
            }
        }

        #endregion

        #region QuanLyNhaCungCap

        public void ThemNhaCungCap()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║    THÊM NHÀ CUNG CẤP MỚI               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Validate mã NCC không trống và không trùng
            string maNCC;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Mã NCC: " + MauReset);
                maNCC = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(maNCC))
                {
                    Console.WriteLine(MauLoi + "  ✖ Mã NCC không được để trống!" + MauReset);
                    trungMa = true;
                }
                else
                {
                    trungMa = dsNhaCungCap.Any(ncc => ncc.MaNCC == maNCC);
                    if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(maNCC) || trungMa);

            NhaCungCap ncc = new NhaCungCap();
            ncc.MaNCC = maNCC;

            // Validate tên NCC không trống
            do
            {
                Console.Write(MauNhap + "  ► Tên NCC: " + MauReset);
                ncc.TenNCC = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                {
                    Console.WriteLine(MauLoi + "  ✖ Tên NCC không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(ncc.TenNCC));

            Console.Write(MauNhap + "  ► Địa chỉ: " + MauReset);
            ncc.DiaChi = Console.ReadLine();

            // Validate SĐT không trống
            do
            {
                Console.Write(MauNhap + "  ► SĐT: " + MauReset);
                ncc.SDT = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ncc.SDT))
                {
                    Console.WriteLine(MauLoi + "  ✖ SĐT không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(ncc.SDT));

            Console.Write(MauNhap + "  ► Email: " + MauReset);
            ncc.Email = Console.ReadLine();

            dsNhaCungCap.Add(ncc);
            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Thêm NCC thành công!" + MauReset);
        }

        public void HienThiNhaCungCap()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║   DANH SÁCH NHÀ CUNG CẤP               ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsNhaCungCap.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            NhaCungCap.HienTieuDe();
            foreach (var ncc in dsNhaCungCap) ncc.Xuat();
            NhaCungCap.HienDuongKe();
            Console.WriteLine(MauThanhCong + "  ✓ Tổng: " + dsNhaCungCap.Count + " NCC" + MauReset);
        }

        public void SuaNhaCungCap()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║     SỬA THÔNG TIN NCC                  ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiNhaCungCap();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã NCC cần sửa: " + MauReset);
            string maNCC = Console.ReadLine();

            NhaCungCap ncc = dsNhaCungCap.FirstOrDefault(x => x.MaNCC == maNCC);
            if (ncc == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "  Thông tin hiện tại:" + MauReset);
            ncc.Xuat();

            Console.WriteLine();
            Console.WriteLine(MauNhap + "  Nhập thông tin mới (để trống nếu không sửa):" + MauReset);

            Console.Write(MauNhap + "  ► Tên: " + MauReset);
            string tenNCC = Console.ReadLine();
            if (!string.IsNullOrEmpty(tenNCC)) ncc.TenNCC = tenNCC;

            Console.Write(MauNhap + "  ► Địa chỉ: " + MauReset);
            string diaChi = Console.ReadLine();
            if (!string.IsNullOrEmpty(diaChi)) ncc.DiaChi = diaChi;

            Console.Write(MauNhap + "  ► SĐT: " + MauReset);
            string sdt = Console.ReadLine();
            if (!string.IsNullOrEmpty(sdt)) ncc.SDT = sdt;

            Console.Write(MauNhap + "  ► Email: " + MauReset);
            string email = Console.ReadLine();
            if (!string.IsNullOrEmpty(email)) ncc.Email = email;

            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Sửa thành công!" + MauReset);
        }

        public void XoaNhaCungCap()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       XÓA NHÀ CUNG CẤP                 ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiNhaCungCap();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã NCC cần xóa: " + MauReset);
            string maNCC = Console.ReadLine();

            NhaCungCap ncc = dsNhaCungCap.FirstOrDefault(x => x.MaNCC == maNCC);
            if (ncc == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            dsNhaCungCap.Remove(ncc);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        public void TimKiemNhaCungCap()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║     TÌM KIẾM NHÀ CUNG CẤP              ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.WriteLine("  1. Tìm theo tên");
            Console.WriteLine("  2. Tìm theo mã");
            Console.WriteLine("  3. Tìm theo SĐT");
            Console.Write(MauNhap + "  Chọn: " + MauReset);
            int chon = int.Parse(Console.ReadLine());

            List<NhaCungCap> ketQua = new List<NhaCungCap>();

            switch (chon)
            {
                case 1:
                    Console.Write(MauNhap + "  ► Tên: " + MauReset);
                    ketQua = dsNhaCungCap.Where(ncc => ncc.TenNCC.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 2:
                    Console.Write(MauNhap + "  ► Mã: " + MauReset);
                    ketQua = dsNhaCungCap.Where(ncc => ncc.MaNCC.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case 3:
                    Console.Write(MauNhap + "  ► SĐT: " + MauReset);
                    ketQua = dsNhaCungCap.Where(ncc => ncc.SDT.Contains(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
            }

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine(MauThanhCong + "  ✓ Kết quả: " + ketQua.Count + " NCC" + MauReset);
            NhaCungCap.HienTieuDe();
            foreach (var ncc in ketQua) ncc.Xuat();
            NhaCungCap.HienDuongKe();
        }

        #endregion

        #region QuanLyDanhMuc

        public void ThemDanhMuc()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      THÊM DANH MỤC MỚI                 ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            // Validate mã DM không trống và không trùng
            string maDM;
            bool trungMa;
            do
            {
                Console.Write(MauNhap + "  ► Mã DM: " + MauReset);
                maDM = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(maDM))
                {
                    Console.WriteLine(MauLoi + "  ✖ Mã DM không được để trống!" + MauReset);
                    trungMa = true;
                }
                else
                {
                    trungMa = dsDanhMuc.Any(dm => dm.MaDM == maDM);
                    if (trungMa) Console.WriteLine(MauLoi + "  ✖ Mã đã tồn tại!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(maDM) || trungMa);

            DanhMuc dm = new DanhMuc();
            dm.MaDM = maDM;

            // Validate tên DM không trống
            do
            {
                Console.Write(MauNhap + "  ► Tên DM: " + MauReset);
                dm.TenDM = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(dm.TenDM))
                {
                    Console.WriteLine(MauLoi + "  ✖ Tên DM không được để trống!" + MauReset);
                }
            } while (string.IsNullOrWhiteSpace(dm.TenDM));

            Console.Write(MauNhap + "  ► Mô tả: " + MauReset);
            dm.MoTa = Console.ReadLine();

            dsDanhMuc.Add(dm);
            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Thêm DM thành công!" + MauReset);
        }

        public void HienThiDanhMuc()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      DANH SÁCH DANH MỤC                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);

            if (dsDanhMuc.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Danh sách trống!" + MauReset);
                return;
            }

            DanhMuc.HienTieuDe();
            foreach (var dm in dsDanhMuc) dm.Xuat();
            DanhMuc.HienDuongKe();
            Console.WriteLine(MauThanhCong + "  ✓ Tổng: " + dsDanhMuc.Count + " DM" + MauReset);
        }

        public void SuaDanhMuc()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║      SỬA THÔNG TIN DM                  ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiDanhMuc();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã DM cần sửa: " + MauReset);
            string maDM = Console.ReadLine();

            DanhMuc dm = dsDanhMuc.FirstOrDefault(x => x.MaDM == maDM);
            if (dm == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "  Thông tin hiện tại:" + MauReset);
            dm.Xuat();

            Console.WriteLine();
            Console.WriteLine(MauNhap + "  Nhập thông tin mới (để trống nếu không sửa):" + MauReset);

            Console.Write(MauNhap + "  ► Tên: " + MauReset);
            string tenDM = Console.ReadLine();
            if (!string.IsNullOrEmpty(tenDM)) dm.TenDM = tenDM;

            Console.Write(MauNhap + "  ► Mô tả: " + MauReset);
            string moTa = Console.ReadLine();
            if (!string.IsNullOrEmpty(moTa)) dm.MoTa = moTa;

            Console.WriteLine();
            Console.WriteLine(MauThanhCong + "  ✓ Sửa thành công!" + MauReset);
        }

        public void XoaDanhMuc()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║         XÓA DANH MỤC                   ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            HienThiDanhMuc();
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Mã DM cần xóa: " + MauReset);
            string maDM = Console.ReadLine();

            DanhMuc dm = dsDanhMuc.FirstOrDefault(x => x.MaDM == maDM);
            if (dm == null)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            dsDanhMuc.Remove(dm);
            Console.WriteLine(MauThanhCong + "  ✓ Xóa thành công!" + MauReset);
        }

        public void TimKiemDanhMuc()
        {
            Console.WriteLine();
            Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
            Console.WriteLine(MauTieuDe + "║       TÌM KIẾM DANH MỤC                ║" + MauReset);
            Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
            Console.WriteLine();

            Console.Write(MauNhap + "  ► Từ khóa: " + MauReset);
            string tuKiem = Console.ReadLine();

            var ketQua = dsDanhMuc.Where(dm => dm.TenDM.Contains(tuKiem, StringComparison.OrdinalIgnoreCase) 
                || dm.MaDM.Contains(tuKiem, StringComparison.OrdinalIgnoreCase)).ToList();

            if (ketQua.Count == 0)
            {
                Console.WriteLine(MauLoi + "  ✖ Không tìm thấy!" + MauReset);
                return;
            }

            DanhMuc.HienTieuDe();
            foreach (var dm in ketQua) dm.Xuat();
            DanhMuc.HienDuongKe();
        }

        #endregion
    }
}
