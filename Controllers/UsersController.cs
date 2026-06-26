using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PETadoptionapp.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace PETadoptionapp.Controllers
{
    public class UsersController : Controller
    {
        private readonly PETadoptionappContext _context;

        public UsersController(PETadoptionappContext context)
        {
            _context = context;
        }

        // 1. عرض جدول المستخدمين (للأدمن فقط)
        public async Task<IActionResult> Index()
        {
            // حماية: إذا لم يكن أدمن يرجعه للرئيسية
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View(await _context.User.ToListAsync());
        }

        // 2. واجهة إنشاء حساب جديد (Register) - GET
        public IActionResult Create()
        {
            return View();
        }

        // 3. دالة حفظ الحساب الجديد في قاعدة البيانات - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,FullName,Email,Phone,PasswordHash")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.User.Add(user);
                await _context.SaveChangesAsync();

                // بعد إنشاء الحساب بنجاح، نوجهه لصفحة تسجيل الدخول
                return RedirectToAction(nameof(Login));
            }
            return View(user);
        }

        // 4. واجهة تسجيل الدخول (Login) - GET
        public IActionResult Login()
        {
            // إذا كان المستخدم مسجل دخوله مسبقاً، نوجهه مباشرة حسب رتبته
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin") return RedirectToAction("Index", "Users");
            if (role == "User") return RedirectToAction("Index", "Home");

            return View();
        }

        // 5. دالة التحقق من تسجيل الدخول وفصل الأدمن عن المستخدم - POST
        // 5. دالة التحقق من تسجيل الدخول وفصل الأدمن عن المستخدم - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            // التأكد من الحروف الكبيرة Email و Password لتطابق الفورم
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ViewBag.ErrorMessage = "الرجاء إدخال البريد الإلكتروني وكلمة المرور!";
                return View();
            }

            // جلب المستخدم بناءً على الإيميل
            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == Email);

            // التحقق من وجود المستخدم ومطابقة كلمة المرور
            if (user != null && user.PasswordHash == Password)
            {
                bool isAdminByEmail = user.Email != null && user.Email.Contains("admin", StringComparison.OrdinalIgnoreCase);
                bool isAdminByName = user.FullName != null && user.FullName.Contains("admin", StringComparison.OrdinalIgnoreCase);

                if (isAdminByEmail || isAdminByName)
                {
                    HttpContext.Session.SetString("UserRole", "Admin");
                    HttpContext.Session.SetString("UserName", user.FullName ?? "مدير النظام");
                    HttpContext.Session.SetInt32("UserId", user.ID);

                    // الأدمن يذهب مباشرة للوحة التحكم الخاصة بالمستخدمين
                    return RedirectToAction("Index", "Users");
                }
                else
                {
                    // المستخدم العادي
                    HttpContext.Session.SetString("UserRole", "User");
                    HttpContext.Session.SetString("UserName", user.FullName ?? "مستخدم");
                    HttpContext.Session.SetInt32("UserId", user.ID);
                    return RedirectToAction("Index", "Home");
                }
            }

            // في حال فشل الدخول
            ViewBag.ErrorMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة!";
            return View();
        }

        // 6. دالة تسجيل الخروج وتنظيف الـ Session

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}