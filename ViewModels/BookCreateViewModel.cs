using System.ComponentModel.DataAnnotations;

namespace BookstoreCatalog.Mvc.ViewModels;

public class BookCreateViewModel
{
    [Required(ErrorMessage = "Mã ISBN của đầu sách không được để trống")]
    [RegularExpression(@"^[0-9\-]{10,17}$", ErrorMessage = "Mã ISBN không hợp lệ (chỉ chứa số và dấu gạch ngang)")]
    public string Isbn { get; set; } = "";

    [Required(ErrorMessage = "Tên đầu sách không được để trống")]
    [StringLength(150, ErrorMessage = "Tên đầu sách không được vượt quá 150 ký tự")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Thể loại sách không được để trống")]
    public string Genre { get; set; } = "";

    [Required(ErrorMessage = "Nhà xuất bản không được để trống")]
    public string Publisher { get; set; } = "";

    [Range(1000, 5000000, ErrorMessage = "Giá bìa phân phối phải nằm trong khoảng từ 1.000 đến 5.000.000 VND")]
    public decimal UnitPrice { get; set; }

    [Range(0, 10000, ErrorMessage = "Số lượng nhập kho phải từ 0 đến 10.000 cuốn")]
    public int Quantity { get; set; }

    [Range(0, 500, ErrorMessage = "Ngưỡng tồn tối thiểu phải từ 0 đến 500 cuốn")]
    public int MinStock { get; set; }
}