using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TK_WEB.Models;

public partial class HangHoa
{
    public int MaHang { get; set; }

    public int MaLoai { get; set; }

    // public string TenHang { get; set; } = null!;

    // public decimal? Gia { get; set; }

    // public string? Anh { get; set; }


    [Required(ErrorMessage = "Phải nhập tên hàng")]
    [StringLength(50, ErrorMessage = "Tên hàng tối đa 50 ký tự")]
    public string TenHang { get; set; } = null!;

    [Required(ErrorMessage = "Phải nhập giá")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Giá phải là số nguyên")]
    [Range(100, 5000, ErrorMessage = "Giá phải từ 100 đến 5000")]
    public decimal? Gia { get; set; }

    [Required(ErrorMessage = "Phải nhập tên file ảnh")]
    [StringLength(100, ErrorMessage = "Tên file ảnh tối đa 100 ký tự")]
    [RegularExpression(@"^.+\.(jpg|png|gif|tiff)$", ErrorMessage = "Ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff")]
    public string? Anh { get; set; }

    public virtual LoaiHang MaLoaiNavigation { get; set; } = null!;
}
