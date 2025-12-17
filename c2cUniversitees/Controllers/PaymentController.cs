using c2cUniversitees.Models;
using c2cUniversitees.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace c2cUniversitees.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // صفحة Checkout
        public IActionResult Checkout(int productId)
        {
            // جلب المنتج مع بيانات البائع
            var product = _context.Products
                                  .Include(p => p.Seller)
                                  .FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
            {
                return NotFound("المنتج غير موجود.");
            }

            return View(product);
        }

        // محاكاة الضغط على "ادفع الآن"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessPayment(int productId)
        {
            var product = _context.Products
                                  .Include(p => p.Seller)
                                  .FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
            {
                TempData["Error"] = "المنتج غير موجود.";
                return RedirectToAction("Checkout", new { productId });
            }

            if (product.IsSold)
            {
                TempData["Error"] = "تم بيع هذا المنتج بالفعل.";
            }
            else
            {
                TempData["Success"] = $"لإتمام عملية الدفع، يرجى التواصل مع البائع من خلال الدردشة لاختيار وسيلة الدفع المناسبة لكلا الطرفين  : {product.Seller?.Username ?? "غير متوفر"}";
            }

            return RedirectToAction("Checkout", new { productId });
        }
    }
}
