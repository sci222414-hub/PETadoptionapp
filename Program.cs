using Microsoft.EntityFrameworkCore;
// السطر السحري الذي يحل مشكلة عدم التعرف على الـ Context
using PETadoptionapp;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("PETadoptionappContext") ?? throw new InvalidOperationException("Connection string 'PETadoptionappContext' not found.");

// ربط سياق قاعدة البيانات
builder.Services.AddDbContext<PETadoptionappContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. تفعيل خدمات الـ Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// جزء إنشاء قاعدة البيانات وتحديثها تلقائياً بذكاء (بدون زرع مسبب للأخطاء)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<PETadoptionappContext>();
        context.Database.Migrate();
    }
    catch (Exception)
    {
        // يتجاهل الخطأ بسلام
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// الطريقة القياسية لملفات الـ CSS والـ JS المستقرة
app.UseStaticFiles();

app.UseRouting();

// 2. تفعيل تشغيل الـ Session
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();