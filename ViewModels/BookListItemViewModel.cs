namespace BookstoreCatalog.Mvc.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Publisher { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }

    public string PriceText => $"{UnitPrice:N0} VND"; // Định dạng tiền tệ 
    public decimal InventoryValue => UnitPrice * Quantity; // Tính toán giá trị tồn kho 
    public string InventoryValueText => $"{InventoryValue:N0} VND";

    // Phân loại trạng thái nghiệp vụ 
    public string StockStatus
    {
        get
        {
            if (Quantity <= 0) return "Hết hàng";
            if (Quantity >= 20) return "Tồn kho cao"; // BỔ SUNG DÒNG NÀY (Bài tập 2)
            if (Quantity <= MinStock) return "Cần nhập thêm";
            return "Còn hàng";
        }
    }

    public string StockStatusClass
    {
        get
        {
            if (Quantity <= 0) return "badge badge-danger";
            if (Quantity >= 20) return "badge badge-info"; // BỔ SUNG DÒNG NÀY (Màu xanh lam nhạt cho tồn cao)
            if (Quantity <= MinStock) return "badge badge-warning";
            return "badge badge-success";
        }
    }
}