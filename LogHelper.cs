using System;
using System.Collections.Generic;
using System.IO;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class LogHelper: Ghi log hoạt động của người dùng
    /// </summary>
    public class LogHelper
    {
        private static string fileLog = "Data/hoatdong.log";
        private static object lockObject = new object();

        /// <summary>
        /// Ghi log hoạt động
        /// </summary>
        public static void GhiLog(string hanhDong, string nguoiDung = "System")
        {
            try
            {
                // Tạo thư mục Data nếu chưa tồn tại
                string thuMuc = Path.GetDirectoryName(fileLog);
                if (!Directory.Exists(thuMuc))
                {
                    Directory.CreateDirectory(thuMuc);
                }

                lock (lockObject)
                {
                    using (StreamWriter sw = new StreamWriter(fileLog, true))
                    {
                        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{nguoiDung}] {hanhDong}";
                        sw.WriteLine(logEntry);
                    }
                }
            }
            catch
            {
                // Không làm gì nếu ghi log thất bại
            }
        }

        /// <summary>
        /// Đọc log gần đây
        /// </summary>
        public static void DocLog(int soDong = 10)
        {
            try
            {
                if (!File.Exists(fileLog))
                {
                    Console.WriteLine("Chưa có log hoạt động.");
                    return;
                }

                Console.WriteLine($"\n=== LOG HOẠT ĐỘNG GẦN ĐÂY ({soDong} dòng cuối) ===\n");
                
                string[] lines = File.ReadAllLines(fileLog);
                int start = Math.Max(0, lines.Length - soDong);
                
                for (int i = start; i < lines.Length; i++)
                {
                    Console.WriteLine(lines[i]);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi đọc log: {ex.Message}");
            }
        }

        /// <summary>
        /// Xóa log cũ
        /// </summary>
        public static void XoaLog()
        {
            try
            {
                if (File.Exists(fileLog))
                {
                    File.Delete(fileLog);
                    Console.WriteLine("Đã xóa log hoạt động.");
                }
                else
                {
                    Console.WriteLine("Không có log để xóa.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xóa log: {ex.Message}");
            }
        }

        /// <summary>
        /// Đọc nhật ký hoạt động - trả về danh sách string
        /// </summary>
        public static List<string> DocNhatKy()
        {
            List<string> logs = new List<string>();
            try
            {
                if (!File.Exists(fileLog))
                {
                    return logs;
                }

                string[] lines = File.ReadAllLines(fileLog);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        logs.Add(line);
                    }
                }
            }
            catch
            {
                // Return empty list if error
            }
            return logs;
        }
    }
}

