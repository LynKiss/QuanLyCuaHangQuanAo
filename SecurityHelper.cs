using System;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class SecurityHelper: Hỗ trợ các chức năng bảo mật
    /// </summary>
    public static class SecurityHelper
    {
        /// <summary>
        /// Mã hóa chuỗi thành MD5
        /// </summary>
        public static string MaHoaMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // Chuyển thành hex
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu (so sánh với hash MD5)
        /// </summary>
        public static bool KiemTraMatKhau(string matKhauNhap, string matKhauDaMaHoa)
        {
            string hashNhap = MaHoaMD5(matKhauNhap);
            return hashNhap == matKhauDaMaHoa;
        }

        /// <summary>
        /// Tạo mã ngẫu nhiên
        /// </summary>
        public static string TaoMaNgauNhien(int doDai)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            char[] result = new char[doDai];
            for (int i = 0; i < doDai; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }
            return new string(result);
        }
    }
}

