using CartFlow.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CartFlow.Web.Controllers;

// [Authorize(Roles = "Admin")] // فك التشفير عنها لو مجهز الـ Roles، أو سيبها للمناقشة عادي
public class AdminController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        // 📊 حساب الإحصائيات مباشرة من قاعدة البيانات
        var totalProducts = await context.Products.CountAsync();

        // حساب عدد المستخدمين المسجلين (تأكد من اسم جدول المستخدمين عندك، غالباً Users)
        var totalUsers = await context.Users.CountAsync();

        // حساب عدد الطلبات (Orders)
        // var totalOrders = await context.Orders.CountAsync(); // فك الكومنت لو عندك جدول Orders

        // حساب إجمالي الأرباح/المبيعات من الطلبات المكتملة
        // var totalRevenue = await context.Orders.SumAsync(o => o.TotalAmount); 

        // تمرير البيانات للـ View عن طريق الـ ViewBag أو ViewModel سريع
        ViewBag.TotalProducts = totalProducts;
        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalOrders = 25; // رقم افتراضي للمناقشة لو الجدول مش جاهز
        ViewBag.TotalRevenue = 14580.50; // رقم افتراضي للمناقشة

        return View();
    }
}