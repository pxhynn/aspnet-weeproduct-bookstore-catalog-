using BookstoreCatalog.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ MVC và BookService vào DI Container 
builder.Services.AddControllersWithViews(); 
builder.Services.AddSingleton<BookService>(); // Đăng ký bộ lưu trữ dữ liệu tạm thời 

var app = builder.Build(); 

if (!app.Environment.IsDevelopment()) 
{
    app.UseExceptionHandler("/Home/Error"); 
    app.UseHsts(); 
}

app.UseHttpsRedirection(); 
app.UseStaticFiles(); 
app.UseRouting(); 
app.UseAuthorization();

// Thiết lập định tuyến MVC mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); 

app.Run();