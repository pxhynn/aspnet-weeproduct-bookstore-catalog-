using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;
using BookstoreCatalog.Mvc.Models;
using System.Linq;

namespace BookstoreCatalog.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    // 1. Trang hiển thị danh sách dạng Card kết hợp tính năng sắp xếp
    public IActionResult Index(string searchString, string sortBy)
    {
        var books = _bookService.GetAll();

        if (!string.IsNullOrEmpty(searchString))
        {
            books = books.Where(b => b.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) 
                                  || b.Isbn.Contains(searchString)
                                  || b.Genre.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        switch (sortBy)
        {
            case "stock_asc": books = books.OrderBy(b => b.Quantity).ToList(); break;
            case "stock_desc": books = books.OrderByDescending(b => b.Quantity).ToList(); break;
        }

        var viewModels = books.Select(ToListItemViewModel).ToList();
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentSort"] = sortBy;

        return View(viewModels);
    }

    // 2. Action GET /Books/Search - Tìm kiếm bằng Model Binding từ Query String
    [HttpGet]
    public IActionResult Search(string? keyword, decimal? minPrice)
    {
        var filteredBooks = _bookService.SearchBooks(keyword, minPrice)
                                       .Select(ToListItemViewModel)
                                       .ToList();

        var searchViewModel = new BookSearchViewModel
        {
            Keyword = keyword ?? "",
            MinPrice = minPrice,
            Books = filteredBooks
        };

        return View(searchViewModel);
    }

    // 3. Action GET /Books/Create - Hiển thị Form trống kèm cấu hình mặc định ban đầu
    [HttpGet]
    public IActionResult Create()
    {
        var defaultModel = new BookCreateViewModel
        {
            Quantity = 5,
            MinStock = 2
        };
        return View(defaultModel);
    }

    // 4. Action POST /Books/Create - Tiếp nhận dữ liệu Form và xác thực an toàn
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model); // Trả lại form kèm thông tin báo lỗi nếu dữ liệu nhập sai quy ước
        }

        _bookService.CreateBook(model);
        
        // Sử dụng TempData để lưu thông báo thành công tạm thời qua chu kỳ Redirect
        TempData["SuccessMessage"] = $"Đã thêm đầu sách '{model.Title}' vào hệ thống kho thành công.";
        
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound();

        var viewModel = new BookDetailViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Genre = book.Genre,
            Publisher = book.Publisher,
            UnitPrice = book.UnitPrice,
            Quantity = book.Quantity,
            MinStock = book.MinStock,
            LastUpdatedAt = book.LastUpdatedAt
        };

        return View(viewModel);
    }

    public IActionResult Stats()
    {
        var stats = _bookService.GetStats();
        return View(stats);
    }

    public IActionResult CategoryInfo()
    {
        return Content("Danh mục hiện có của nhà sách: Toán Học, Công Nghệ Thông Tin, Ngoại Ngữ, Thiết Bị Hỗ Trợ, Thiết Bị Công Nghệ");
    }

    private BookListItemViewModel ToListItemViewModel(Book book)
    {
        return new BookListItemViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Genre = book.Genre,
            Publisher = book.Publisher,
            UnitPrice = book.UnitPrice,
            Quantity = book.Quantity,
            MinStock = book.MinStock
        };
    }
}