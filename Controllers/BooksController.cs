using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreCatalog.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService) 
    {
        _bookService = bookService; 
    }

    // Trang hiển thị toàn bộ danh sách sách: Books/
    public IActionResult Index(string searchString, string sortBy)
    {
        var books = _bookService.GetAll();

        if (!string.IsNullOrEmpty(searchString))
        {
            books = books.Where(b => b.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) 
                                || b.Isbn.Contains(searchString)
                                || b.Genre.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                        .ToList();
        }

        switch (sortBy)
        {
            case "stock_asc":
                books = books.OrderBy(b => b.Quantity).ToList();
                break;
            case "stock_desc":
                books = books.OrderByDescending(b => b.Quantity).ToList();
                break;
            default:
                break;
        }

        var viewModels = books.Select(ToListItemViewModel).ToList();

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentSort"] = sortBy;

        return View(viewModels);
    }

    // Trang hiển thị thông tin chi tiết: /Books/Detail/{id} 
    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id); 
        if (book == null)
        {
            // Trả về Not Found 404 nếu không tìm thấy ID sách
            return NotFound($"Không tìm thấy cuốn sách nào có mã hệ thống ID = {id}"); 
        }
        var viewModel = ToDetailViewModel(book); 
        return View(viewModel); 
    }

    // Trang hiển thị dashboard thống kê: /Books/Stats 
    public IActionResult Stats()
    {
        var stats = _bookService.GetStats();
        return View(stats); 
    }

    public IActionResult Welcome()
    {
        return Content("Chào mừng đến với Hệ thống quản lý Kho đầu sách Mini Bookstore!"); 
    }

    public IActionResult BookJson()
    {
        var books = _bookService.GetAll() 
                                .Select(b => new { b.Id, b.Isbn, b.Title, b.Genre, b.UnitPrice, b.Quantity });
        return Json(books);
    }

    public IActionResult GoToList()
    {
        return RedirectToAction(nameof(Index)); 
    }

    public IActionResult Force404()
    {
        return NotFound("Đây là trang phản hồi lỗi 404 Demo từ Action Force404."); 
    }

    private static BookListItemViewModel ToListItemViewModel(Book book)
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

    private static BookDetailViewModel ToDetailViewModel(Book book) 
    {
        return new BookDetailViewModel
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
    }

    public IActionResult CategoryInfo()
    {
        return Content("Danh mục hiện có của nhà sách: Toán Học, Công Nghệ Thông Tin, Ngoại Ngữ, Thiết Bị Hỗ Trợ, Thiết Bị Công Nghệ");
    }
}