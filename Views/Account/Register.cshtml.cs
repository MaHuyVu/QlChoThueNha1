/* 1. File: RegisterModel.cshtml.cs - Xử lý backend cho trang Đăng ký */
/* Người viết: [Tên] - Phiên bản: 1.0 - Ngày: 06/05/2026 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QlChoThueNha1.Views.Account // 2. Module: Xác thực người dùng
{
    /* 3. Class: RegisterModel - Điều phối dữ liệu giữa View và Database */
    public class RegisterModel : PageModel
    {
        /* 4. Function: OnGet() - Khởi tạo trang khi truy cập lần đầu 
           - Tham số: Không - Trả về: Void */
        public void OnGet()
        {
            // 5. Logic: Hiện để trống (Dùng để reset form hoặc xóa thông báo cũ)
        }
    }
}