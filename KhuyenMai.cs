using System;
using System.Collections.Generic;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class KhuyenMai: Quản lý các chương trình khuyến mãi
    /// </summary>
    public class KhuyenMai
    {
        public string MaKM { get; set; }           // Mã khuyến mãi
        public string TenKM { get; set; }          // Tên chương trình
        public double PhanTramGiam { get; set; }    // Phần trăm giảm giá
        public double GiamToiDa { get; set; }       // Giảm tối đa
        public DateTime NgayBatDau { get; set; }   // Ngày bắt đầu
        public DateTime NgayKetThuc { get; set; }  // Ngày kết thúc
        public int SoLuong { get; set; }            // Số lượng mã (0 = không giới hạn)
        public int SoLuongDaSuDung { get; set; }   // Số lượng đã sử dụng
        public bool ConHieuLuc { get; set; }        // Còn hiệu lực không

        public KhuyenMai()
        {
            MaKM = "";
            TenKM = "";
            PhanTramGiam = 0;
            GiamToiDa = 0;
            NgayBatDau = DateTime.Now;
            NgayKetThuc = DateTime.Now;
            SoLuong = 0;
            SoLuongDaSuDung = 0;
            ConHieuLuc = true;
        }

        public KhuyenMai(string maKM, string tenKM, double phanTramGiam, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            MaKM = maKM;
            TenKM = tenKM;
            PhanTramGiam = phanTramGiam;
            GiamToiDa = 0;
            NgayBatDau = ngayBatDau;
            NgayKetThuc = ngayKetThuc;
            SoLuong = 0;
            SoLuongDaSuDung = 0;
            ConHieuLuc = true;
        }

        /// <summary>
        /// Kiểm tra khuyến mãi còn hiệu lực không
        /// </summary>
        public bool KiemTraHieuLuc()
        {
            DateTime now = DateTime.Now;
            if (now < NgayBatDau || now > NgayKetThuc)
                return false;
            if (SoLuong > 0 && SoLuongDaSuDung >= SoLuong)
                return false;
            return true;
        }

        /// <summary>
        /// Tính giá sau giảm giá
        /// </summary>
        public double TinhGiaSauGiam(double giaGoc)
        {
            if (!KiemTraHieuLuc())
                return giaGoc;

            double giam = giaGoc * PhanTramGiam / 100;
            if (GiamToiDa > 0 && giam > GiamToiDa)
                giam = GiamToiDa;

            return giaGoc - giam;
        }

        /// <summary>
        /// Sử dụng mã khuyến mãi
        /// </summary>
        public bool SuDung()
        {
            if (!KiemTraHieuLuc())
                return false;
            
            SoLuongDaSuDung++;
            return true;
        }

        public void Xuat()
        {
            string status = KiemTraHieuLuc() ? "✅ Còn hiệu lực" : "❌ Hết hiệu lực";
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-10}|{3,-15}|{4,-15}|{5,-15}|", 
                MaKM, TenKM, PhanTramGiam + "%", 
                NgayBatDau.ToString("dd/MM/yyyy"), 
                NgayKetThuc.ToString("dd/MM/yyyy"),
                status);
        }

        public static void HienTieuDe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 10), new string('-', 20), new string('-', 10), 
                new string('-', 15), new string('-', 15), new string('-', 15));
            Console.WriteLine("|{0,-10}|{1,-20}|{2,-10}|{3,-15}|{4,-15}|{5,-15}|", 
                "Mã KM", "Tên khuyến mãi", "Giảm %", "Ngày bắt đầu", "Ngày kết thúc", "Trạng thái");
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 10), new string('-', 20), new string('-', 10), 
                new string('-', 15), new string('-', 15), new string('-', 15));
        }

        public static void HienDuongKe()
        {
            Console.WriteLine("+{0}+{1}+{2}+{3}+{4}+{5}+", 
                new string('-', 10), new string('-', 20), new string('-', 10), 
                new string('-', 15), new string('-', 15), new string('-', 15));
        }

        public string ToStringLuu()
        {
            return MaKM + "|" + TenKM + "|" + PhanTramGiam + "|" + GiamToiDa + "|" + 
                   NgayBatDau.ToString("yyyy-MM-dd") + "|" + NgayKetThuc.ToString("yyyy-MM-dd") + "|" + 
                   SoLuong + "|" + SoLuongDaSuDung;
        }

        public static KhuyenMai Parse(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length >= 8)
            {
                KhuyenMai km = new KhuyenMai();
                km.MaKM = parts[0];
                km.TenKM = parts[1];
                km.PhanTramGiam = double.Parse(parts[2]);
                km.GiamToiDa = double.Parse(parts[3]);
                km.NgayBatDau = DateTime.Parse(parts[4]);
                km.NgayKetThuc = DateTime.Parse(parts[5]);
                km.SoLuong = int.Parse(parts[6]);
                km.SoLuongDaSuDung = int.Parse(parts[7]);
                return km;
            }
            return new KhuyenMai();
        }
    }
}

