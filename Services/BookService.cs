using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Isbn = "978-604-1-1234-5", Title = "Đại Số Tuyến Tính Nâng Cao", Genre = "Toán Học", Publisher = "NXB Đại Học Quốc Gia", UnitPrice = 125000, Quantity = 25, MinStock = 5, LastUpdatedAt = new DateTime(2026, 5, 10, 8, 30, 0) },
        new Book { Id = 2, Isbn = "978-604-2-5678-9", Title = "Mạng Neural và Deep Learning", Genre = "Công Nghệ Thông Tin", Publisher = "NXB Khoa Học Kỹ Thuật", UnitPrice = 340000, Quantity = 4, MinStock = 6, LastUpdatedAt = new DateTime(2026, 5, 12, 14, 15, 0) },
        new Book { Id = 3, Isbn = "978-604-3-9999-1", Title = "Giáo Trình Hán Ngữ Quyển 3", Genre = "Ngoại Ngữ", Publisher = "NXB Tổng Hợp TPHCM", UnitPrice = 95000, Quantity = 0, MinStock = 4, LastUpdatedAt = new DateTime(2026, 5, 14, 9, 0, 0) },
        new Book { Id = 4, Isbn = "978-604-4-1111-2", Title = "Xác Suất Thống Kê Trong Khoa Học Dữ Liệu", Genre = "Toán Học", Publisher = "NXB Giáo Dục", UnitPrice = 180000, Quantity = 12, MinStock = 3, LastUpdatedAt = new DateTime(2026, 5, 15, 16, 45, 0) },

        new Book { Id = 5, Isbn = "978-604-5-0000-1", Title = "Loa trợ giảng", Genre = "Thiết Bị Hỗ Trợ", Publisher = "Sony Vietnam", UnitPrice = 450000, Quantity = 22, MinStock = 3, LastUpdatedAt = new DateTime(2026, 5, 16, 10, 0, 0) },
        new Book { Id = 6, Isbn = "978-604-5-0000-2", Title = "Bảng vẽ điện tử", Genre = "Thiết Bị Công Nghệ", Publisher = "Wacom Distributor", UnitPrice = 1200000, Quantity = 2, MinStock = 4, LastUpdatedAt = new DateTime(2026, 5, 16, 11, 30, 0) },
        new Book { Id = 7, Isbn = "978-604-6-1122-3", Title = "Sách Bài Tập Hình Học Không Gian 10", Genre = "Toán Học", Publisher = "NXB Giáo Dục Việt Nam", UnitPrice = 45000, Quantity = 40, MinStock = 10, LastUpdatedAt = new DateTime(2026, 5, 17, 7, 15, 0) },
        new Book { Id = 8, Isbn = "978-604-7-5566-7", Title = "Bút Máy Cao Cấp Luyện Chữ Đẹp", Genre = "Văn Phòng Phẩm", Publisher = "Thiên Long Group", UnitPrice = 85000, Quantity = 0, MinStock = 5, LastUpdatedAt = new DateTime(2026, 5, 17, 15, 20, 0) }
    };

    public List<Book> GetAll() => _books;

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    //Lọc dữ liệu (+ Publisher)
    public List<Book> SearchBooks(string? keyword, decimal? minPrice)
    {
        var query = _books.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b => 
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Genre.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Publisher.Contains(keyword, StringComparison.OrdinalIgnoreCase)); // Làm thêm Bài tập 1
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => b.UnitPrice >= minPrice.Value);
        }

        return query.ToList();
    }

    //Thêm sách mới
    public Book CreateBook(BookCreateViewModel model)
    {
        var nextId = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        
        var newBook = new Book
        {
            Id = nextId,
            Isbn = model.Isbn, // Làm thêm Bài tập 2
            Title = model.Title,
            Genre = model.Genre,
            Publisher = model.Publisher,
            UnitPrice = model.UnitPrice,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            LastUpdatedAt = DateTime.Now
        };

        _books.Add(newBook);
        return newBook;
    }
    
    public BookStatsViewModel GetStats()
    {
        var totalTitles = _books.Count;
        var totalQty = _books.Sum(b => b.Quantity);
        var totalVal = _books.Sum(b => b.UnitPrice * b.Quantity);
        var outOfStock = _books.Count(b => b.Quantity <= 0);
        var needReorder = _books.Count(b => b.Quantity > 0 && b.Quantity <= b.MinStock);

        var inventoryValues = _books.Select(b => b.UnitPrice * b.Quantity).ToList();
        var maxVal = inventoryValues.Any() ? inventoryValues.Max() : 0;
        var avgVal = totalTitles > 0 ? totalVal / totalTitles : 0;
        var avgQty = totalTitles > 0 ? (double)totalQty / totalTitles : 0;

        return new BookStatsViewModel
        {
            TotalBookTitles = totalTitles,
            TotalQuantity = totalQty,
            TotalInventoryValue = totalVal,
            OutOfStockCount = outOfStock,
            NeedReorderCount = needReorder,
            MaxInventoryValue = maxVal,
            AvgInventoryValue = avgVal,
            AvgQuantityPerTitle = avgQty
        };
    }
}