using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
//lưu thông tin nhà cho thuê
namespace QlChoThueNha1.Models
{
    public class House
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên nhà là bắt buộc")]//lưu tên nhà
        [MaxLength(200)]
        [Display(Name = "Tên nhà")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
        [MaxLength(300)]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }//lưu địa chỉ nhà

        [Required(ErrorMessage = "Giá thuê là bắt buộc")]
        [Range(100000, 1000000000, ErrorMessage = "Giá từ 100,000đ - 1,000,000,000đ")]
        [Display(Name = "Giá thuê/tháng")]
        [Column(TypeName = "decimal(18,0)")]//lưu giá thuê nhà
        public decimal Price { get; set; }//lưu giá thuê nhà

        [Required(ErrorMessage = "Diện tích là bắt buộc")]
        [Range(10, 1000, ErrorMessage = "Diện tích từ 10m² - 1000m²")]
        [Display(Name = "Diện tích (m²)")]
        public double Area { get; set; }//lưu diện tích nhà

        [MaxLength(1000)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Available"; //lưu trạng thái nhà(còn trống hay đã thuê)

        [MaxLength(500)]
        [Display(Name = "Hình ảnh")]
        public string? ImageUrl { get; set; }//lưu đường dẫn hình ảnh nhà

        // Foreign key
        [Required]
        [Display(Name = "Loại nhà")]
        public int HouseTypeId { get; set; }//lưu loại nhà (ví dụ: căn hộ, nhà phố, biệt thự)

        // Navigation property
        [ForeignKey("HouseTypeId")]
        public HouseType? HouseType { get; set; }//Cho phép truy cập dữ liệu loại nhà từ 1 nhà cụ thể

        // Navigation property
        public ICollection<RentalRequest>? RentalRequests { get; set; }


    }
}