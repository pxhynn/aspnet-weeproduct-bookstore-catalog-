namespace BookstoreCatalog.Mvc.ViewModels;

public class BookStatsViewModel
{
    public int TotalBookTitles { get; set; } // Tổng số đầu sách
    public int TotalQuantity { get; set; } // Tổng số lượng bản sách
    public decimal TotalInventoryValue { get; set; } // Tổng giá trị tồn kho
    public int OutOfStockCount { get; set; } // Số đầu sách đã hết hàng
    public int NeedReorderCount { get; set; } // Số đầu sách cần nhập thêm

    public decimal MaxInventoryValue { get; set; } // Giá trị tồn kho cao nhất
    public decimal AvgInventoryValue { get; set; } // Giá trị tồn kho trung bình mỗi sản phẩm
    public double AvgQuantityPerTitle { get; set; } // Số lượng trung bình mỗi sản phẩm

    // Định dạng chuỗi hiển thị
    public string TotalInventoryValueText => $"{TotalInventoryValue:N0}"; // Tách riêng số thô để bỏ vào ô Card lớn
    public string MaxInventoryValueText => $"{MaxInventoryValue:N0} VND";
    public string AvgInventoryValueText => $"{AvgInventoryValue:N0} VND";
}