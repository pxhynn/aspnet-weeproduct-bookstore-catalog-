namespace BookstoreCatalog.Mvc.Models;

public class Book
{
    public int Id { get; set; }
    public string Isbn { get; set; } = ""; // Mã sách tiêu chuẩn quốc tế
    public string Title { get; set; } = ""; // Tên sách
    public string Genre { get; set; } = ""; // Thể loại sách
    public string Publisher { get; set; } = ""; // Nhà xuất bản
    public decimal UnitPrice { get; set; } // Giá bìa
    public int Quantity { get; set; } // Số lượng tồn kho
    public int MinStock { get; set; } // Mức tồn tối thiểu để cảnh báo nhập hàng
    public DateTime LastUpdatedAt { get; set; } // Thời gian cập nhật thông tin cuối cùng
}