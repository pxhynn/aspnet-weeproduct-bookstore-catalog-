namespace BookstoreCatalog.Mvc.ViewModels;

public class BookDetailViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Publisher { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public string PriceText => $"{UnitPrice:N0} VND";
    public decimal InventoryValue => UnitPrice * Quantity;
    public string InventoryValueText => $"{InventoryValue:N0} VND";
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");

    public string StockStatus
    {
        get
        {
            if (Quantity <= 0) return "Hết hàng";
            if (Quantity <= MinStock) return "Cần nhập thêm";
            return "Còn hàng";
        }
    }

    public string ReorderSuggestion
    {
        get
        {
            if (Quantity <= 0) return "Cần nhập hàng ngay lập tức vì sách đã hết hàng trong kho."; 
            if (Quantity <= MinStock) return $"Nên lên đơn nhập thêm. Tồn kho hiện tại chỉ còn {Quantity} cuốn, dưới mức tối thiểu là {MinStock}.";
            return "Tồn kho an toàn, chưa cần nhập thêm.";
        }
    }

    public string StockStatusClass
    {
        get
        {
            if (Quantity <= 0) return "badge badge-danger";
            if (Quantity >= 20) return "badge badge-info"; 
            if (Quantity <= MinStock) return "badge badge-warning";
            return "badge badge-success";
        }
    }
}