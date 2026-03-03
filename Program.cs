using System;
using System.Text;

namespace QuanLyCuaHangQuanAo
{
    /// <summary>
    /// Class Program: Điểm khởi đầu của chương trình
    /// </summary>
    class Program
    {
        /// <summary>
        /// Hàm Main: Điểm khởi đầu của chương trình
        /// </summary>
        static void Main(string[] args)
        {
            // Thiết lập mã hóa UTF-8 cho console để hiển thị tiếng Việt có dấu
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            
            // Hiển thị thông báo chào mừng
            Console.WriteLine("=================================================");
            Console.WriteLine("   CHƯƠNG TRÌNH QUẢN LÝ CỬA HÀNG QUẦN ÁO");
            Console.WriteLine("=================================================");
            Console.WriteLine("Ngôn ngữ: C# | .NET 9.0");
            Console.WriteLine("Sinh Viên : Nguyễn Hữu Linh");
            Console.WriteLine("=================================================");
            Console.WriteLine("\nNhấn Enter để bắt đầu...");
            Console.ReadLine();

            // Tạo đối tượng Menu và hiển thị menu đăng nhập
            Menu menu = new Menu();
            menu.HienMenuDangNhap();
        }
    }
}
