/* 1. File: LoginModel.cshtml.cs - Xử lý logic backend trang Login */
/* Người viết: [Tên] - Phiên bản: 1.0 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QlChoThueNha1.Views.Account // 2. Module: Quản lý xác thực
{
    /* 3. Class: LoginModel 
       - Mục đích: Kết nối dữ liệu giữa giao diện và hệ thống. */
    public class LoginModel : PageModel
    {
        /* 4. Function: OnGet()
           - Mục đích: Khởi tạo trang khi người dùng truy cập.
           - Tham số: Không - Trả về: Void. */
        public void OnGet()
        {
            // 5. Logic: Hiện tại để trống (Chờ xử lý load dữ liệu ban đầu)
        }
    }
}