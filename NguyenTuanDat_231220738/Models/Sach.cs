using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NguyenTuanDat_231220738.Models;

public partial class Sach
{
    public int MaSach { get; set; }

    public int MaLoai { get; set; }

    public string TenSach { get; set; } = null!;
    [Range(100,5000,ErrorMessage ="Gia tu 100->5000")]
    public decimal? GiaBan { get; set; }
    [RegularExpression(@".*\.(jpg|png|gif|tiff)$",ErrorMessage ="Nhap cho chuan vao")]
    public string? AnhBia { get; set; }

    public virtual LoaiSach? MaLoaiNavigation { get; set; }
}
