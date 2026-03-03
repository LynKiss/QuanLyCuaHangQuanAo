using System;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class Menu: Hien thi va xu ly menu dieu khien chuong trinh
    /// </summary>
    public class Menu
    {
        private XuLy xl = new XuLy();
        private LuuTru lt = new LuuTru();
        
        private const int ChieuRong = 70;
        private const string MauTieuDe = "\x1B[1;36m";
        private const string MauChon = "\x1B[1;42m";
        private const string MauThuong = "\x1B[0;37m";
        private const string MauVien = "\x1B[1;33m";
        private const string MauDelim = "\x1B[1;32m";
        private const string MauReset = "\x1B[0m";

        private void VeDelimCuoi()
        {
            Console.WriteLine(MauDelim + "╚" + new string('═', ChieuRong) + "══╝" + MauReset);
        }

        private int HienMenu(string[] cacLuaChon, string tieuDe)
        {
            int viTriHienTai = 0;
            ConsoleKeyInfo keyInfo;

            do
            {
                Console.Clear();
                int canhLeTieuDe = (ChieuRong + 2 - tieuDe.Length) / 2;

                Console.WriteLine(MauVien + "╔" + new string('═', ChieuRong + 2) + "╗" + MauReset);
                Console.WriteLine(MauVien + "║" + new string(' ', ChieuRong + 2) + "║" + MauReset);
                Console.Write(MauVien + "║" + MauTieuDe);
                Console.Write(new string(' ', canhLeTieuDe));
                Console.Write(tieuDe);
                Console.WriteLine(new string(' ', ChieuRong + 2 - canhLeTieuDe - tieuDe.Length) + MauVien + "║" + MauReset);
                Console.WriteLine(MauVien + "║" + new string(' ', ChieuRong + 2) + "║" + MauReset);
                VeDelimCuoi();

                for (int i = 0; i < cacLuaChon.Length; i++)
                {
                    Console.Write(MauVien + "║ " + MauReset);
                    if (i == viTriHienTai)
                    {
                        Console.Write(MauChon + "▶ " + cacLuaChon[i] + " " + MauReset);
                        Console.Write(new string(' ', ChieuRong - 2 - cacLuaChon[i].Length));
                    }
                    else
                    {
                        Console.Write(MauThuong + "  " + cacLuaChon[i] + MauReset);
                        Console.Write(new string(' ', ChieuRong - 2 - cacLuaChon[i].Length));
                    }
                    Console.WriteLine(MauVien + " ║" + MauReset);
                }

                VeDelimCuoi();
                Console.WriteLine(MauVien + "║" + MauDelim + "  Sử dụng: ↑ ↓ để di chuyển  |  Enter để chọn  " + MauVien + "                         ║" + MauReset);
                Console.WriteLine(MauVien + "╚" + new string('═', ChieuRong + 2) + "╝" + MauReset);

                keyInfo = Console.ReadKey(true);
                if (keyInfo.Key == ConsoleKey.UpArrow)
                    viTriHienTai = (viTriHienTai - 1 + cacLuaChon.Length) % cacLuaChon.Length;
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                    viTriHienTai = (viTriHienTai + 1) % cacLuaChon.Length;

            } while (keyInfo.Key != ConsoleKey.Enter);

            return viTriHienTai;
        }

        private void HienThongBao(string thongBao, bool isLoi = false)
        {
            string mau = isLoi ? "\x1B[1;31m" : "\x1B[1;32m";
            int canhLe = (ChieuRong + 2 - thongBao.Length) / 2;
            
            Console.WriteLine();
            Console.WriteLine(MauVien + "╔" + new string('═', ChieuRong + 2) + "╗" + MauReset);
            Console.WriteLine(MauVien + "║" + new string(' ', canhLe) + mau + "► " + thongBao + MauReset + new string(' ', ChieuRong + 2 - canhLe - thongBao.Length - 3) + MauVien + "║" + MauReset);
            Console.WriteLine(MauVien + "╚" + new string('═', ChieuRong + 2) + "╝" + MauReset);
            Console.WriteLine();
            Console.WriteLine(MauThuong + "   Nhấn Enter để tiếp tục..." + MauReset);
            Console.ReadLine();
        }

        /// <summary>
        /// Menu dang nhap/dang ky khi khoi dong
        /// </summary>
        public void HienMenuDangNhap()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            
            lt.DocTatCa(xl);

            while (true)
            {
                string[] cacLuaChon = new string[]
                {
                    "Đăng nhập",
                    "Đăng ký tài khoản mới",
                    "Thoát chương trình"
                };

                int chon = HienMenu(cacLuaChon, "ĐĂNG NHẬP HỆ THỐNG");

                switch (chon)
                {
                    case 0:
                        if (xl.HienMenuDangNhap())
                            HienMenuChinh();
                        break;
                    case 1:
                        xl.DangKy();
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine(MauTieuDe + "╔════════════════════════════════════════╗" + MauReset);
                        Console.WriteLine(MauTieuDe + "║  Cảm ơn bạn đã sử dụng chương trình!   ║" + MauReset);
                        Console.WriteLine(MauTieuDe + "╚════════════════════════════════════════╝" + MauReset);
                        return;
                }
            }
        }

        /// <summary>
        /// Menu chinh sau khi dang nhap
        /// </summary>
        public void HienMenuChinh()
        {
            while (true)
            {
                string infoUser = xl.taiKhoanHienTai != null 
                    ? $" | Xin chào: {xl.taiKhoanHienTai.HoTen} ({xl.taiKhoanHienTai.VaiTro})" 
                    : "";

                string[] cacLuaChon = new string[]
                {
                    "Quản lý sản phẩm",
                    "Quản lý khách hàng",
                    "Quản lý hóa đơn",
                    "Quản lý kho",
                    "Quản lý nhân viên",
                    "Quản lý khuyến mãi",
                    "Quản lý nhà cung cấp",
                    "Quản lý danh mục",
                    "Quản lý tài khoản",
                    "Thống kê",
                    "Lưu dữ liệu",
                    "Đăng xuất"
                };

                int chon = HienMenu(cacLuaChon, "QUẢN LÝ CỬA HÀNG QUẦN ÁO" + infoUser);

                switch (chon)
                {
                    case 0: MenuSanPham(); break;
                    case 1: MenuKhachHang(); break;
                    case 2: MenuHoaDon(); break;
                    case 3: MenuKho(); break;
                    case 4: MenuNhanVien(); break;
                    case 5: MenuKhuyenMai(); break;
                    case 6: MenuNhaCungCap(); break;
                    case 7: MenuDanhMuc(); break;
                    case 8: MenuTaiKhoan(); break;
                    case 9: MenuThongKe(); break;
                    case 10:
                        lt.LuuTatCa(xl);
                        HienThongBao("Đã lưu dữ liệu thành công!");
                        break;
                    case 11:
                        xl.DangXuat();
                        HienThongBao("Đã đăng xuất!");
                        return;
                }
            }
        }

        private void MenuSanPham()
        {
            string[] cacLuaChon = new string[]
            {
                "Thêm sản phẩm",
                "Hiển thị sản phẩm",
                "Sửa sản phẩm (có danh sách)",
                "Xóa sản phẩm",
                "Tìm sản phẩm",
                "Sắp xếp sản phẩm",
                "Lọc sản phẩm",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ SẢN PHẨM");

                switch (chon)
                {
                    case 0: xl.ThemSanPham(); break;
                    case 1: xl.HienThiSanPham(); break;
                    case 2: xl.SuaSanPham(); break;
                    case 3: xl.XoaSanPham(); break;
                    case 4: xl.TimKiemSanPham(); break;
                    case 5: xl.SapXepSanPhamTheoGia(); break;
                    case 6: xl.LocSanPham(); break;
                    case 7: return;
                }

                if (chon != 7)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 7);
        }

        private void MenuKhachHang()
        {
            string[] cacLuaChon = new string[]
            {
                "Thêm khách hàng",
                "Hiển thị khách hàng",
                "Sửa khách hàng",
                "Xóa khách hàng",
                "Tìm khách hàng",
                "Xem lịch sử mua hàng",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ KHÁCH HÀNG");

                switch (chon)
                {
                    case 0: xl.ThemKhachHang(); break;
                    case 1: xl.HienThiKhachHang(); break;
                    case 2: xl.SuaKhachHang(); break;
                    case 3: xl.XoaKhachHang(); break;
                    case 4: xl.TimKiemKhachHang(); break;
                    case 5: xl.XemLichSuMuaHang(); break;
                    case 6: return;
                }

                if (chon != 6)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 6);
        }

        private void MenuHoaDon()
        {
            string[] cacLuaChon = new string[]
            {
                "Tạo hóa đơn",
                "Hiển thị hóa đơn",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ HÓA ĐƠN");

                switch (chon)
                {
                    case 0: xl.TaoHoaDon(); break;
                    case 1: xl.HienThiHoaDon(); break;
                    case 2: return;
                }

                if (chon != 2)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 2);
        }

        private void MenuKho()
        {
            string[] cacLuaChon = new string[]
            {
                "Nhập kho",
                "Cảnh báo tồn kho thấp",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ KHO");

                switch (chon)
                {
                    case 0: xl.NhapKho(); break;
                    case 1: xl.CanhBaoTonKho(); break;
                    case 2: return;
                }

                if (chon != 2)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 2);
        }

        private void MenuNhanVien()
        {
            if (!xl.LaAdmin())
            {
                HienThongBao("Chỉ Admin mới có quyền truy cập!", true);
                return;
            }

            string[] cacLuaChon = new string[]
            {
                "Thêm nhân viên",
                "Hiển thị nhân viên",
                "Sửa nhân viên",
                "Xóa nhân viên",
                "Tìm nhân viên",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ NHÂN VIÊN");

                switch (chon)
                {
                    case 0: xl.ThemNhanVien(); break;
                    case 1: xl.HienThiNhanVien(); break;
                    case 2: xl.SuaNhanVien(); break;
                    case 3: xl.XoaNhanVien(); break;
                    case 4: xl.TimKiemNhanVien(); break;
                    case 5: return;
                }

                if (chon != 5)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 5);
        }

        private void MenuKhuyenMai()
        {
            if (!xl.LaAdmin())
            {
                HienThongBao("Chỉ Admin mới có quyền truy cập!", true);
                return;
            }

            string[] cacLuaChon = new string[]
            {
                "Thêm khuyến mãi",
                "Hiển thị khuyến mãi",
                "Xóa khuyến mãi",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ KHUYẾN MÃI");

                switch (chon)
                {
                    case 0: xl.ThemKhuyenMai(); break;
                    case 1: xl.HienThiKhuyenMai(); break;
                    case 2: xl.XoaKhuyenMai(); break;
                    case 3: return;
                }

                if (chon != 3)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 3);
        }

        private void MenuNhaCungCap()
        {
            if (!xl.LaAdmin())
            {
                HienThongBao("Chỉ Admin mới có quyền truy cập!", true);
                return;
            }

            string[] cacLuaChon = new string[]
            {
                "Thêm nhà cung cấp",
                "Hiển thị nhà cung cấp",
                "Sửa nhà cung cấp",
                "Xóa nhà cung cấp",
                "Tìm nhà cung cấp",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ NHÀ CUNG CẤP");

                switch (chon)
                {
                    case 0: xl.ThemNhaCungCap(); break;
                    case 1: xl.HienThiNhaCungCap(); break;
                    case 2: xl.SuaNhaCungCap(); break;
                    case 3: xl.XoaNhaCungCap(); break;
                    case 4: xl.TimKiemNhaCungCap(); break;
                    case 5: return;
                }

                if (chon != 5)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 5);
        }

        private void MenuDanhMuc()
        {
            if (!xl.LaAdmin())
            {
                HienThongBao("Chỉ Admin mới có quyền truy cập!", true);
                return;
            }

            string[] cacLuaChon = new string[]
            {
                "Thêm danh mục",
                "Hiển thị danh mục",
                "Sửa danh mục",
                "Xóa danh mục",
                "Tìm danh mục",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ DANH MỤC");

                switch (chon)
                {
                    case 0: xl.ThemDanhMuc(); break;
                    case 1: xl.HienThiDanhMuc(); break;
                    case 2: xl.SuaDanhMuc(); break;
                    case 3: xl.XoaDanhMuc(); break;
                    case 4: xl.TimKiemDanhMuc(); break;
                    case 5: return;
                }

                if (chon != 5)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 5);
        }

        private void MenuTaiKhoan()
        {
            if (!xl.LaAdmin())
            {
                HienThongBao("Chỉ Admin mới có quyền truy cập!", true);
                return;
            }

            string[] cacLuaChon = new string[]
            {
                "Hiển thị tài khoản",
                "Đổi mật khẩu",
                "Xem nhật ký hoạt động",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "QUẢN LÝ TÀI KHOẢN");

                switch (chon)
                {
                    case 0: xl.HienThiTaiKhoan(); break;
                    case 1: xl.DoiMatKhau(); break;
                    case 2: xl.XemNhatKy(); break;
                    case 3: return;
                }

                if (chon != 3)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 3);
        }

        private void MenuThongKe()
        {
            string[] cacLuaChon = new string[]
            {
                "Tổng doanh thu",
                "Doanh thu theo ngày",
                "Doanh thu theo tháng",
                "Sản phẩm bán nhiều nhất",
                "Top 5 sản phẩm bán chạy",
                "Quay lại"
            };

            int chon;
            do
            {
                chon = HienMenu(cacLuaChon, "THỐNG KÊ");

                switch (chon)
                {
                    case 0: xl.ThongKeDoanhThu(); break;
                    case 1: xl.ThongKeDoanhThuTheoNgay(); break;
                    case 2: xl.ThongKeDoanhThuTheoThang(); break;
                    case 3: xl.SanPhamBanNhieuNhat(); break;
                    case 4: xl.Top5SanPhamBanChay(); break;
                    case 5: return;
                }

                if (chon != 5)
                {
                    Console.WriteLine("\nNhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != 5);
        }
    }
}

