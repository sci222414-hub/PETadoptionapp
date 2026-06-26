using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PETadoptionapp.Models;

namespace PETadoptionapp.Controllers
{
    public class AdoptionRequestsController : Controller
    {
        private readonly PETadoptionappContext _context;

        public AdoptionRequestsController(PETadoptionappContext context)
        {
            _context = context;
        }

        // 1. واجهة جدول المطابقة الرئيسي للأدمن
        public async Task<IActionResult> Index()
        {
            var requests = await _context.AdoptionRequests
                .Include(r => r.Pet)
                .Include(r => r.User)
                .ToListAsync();
            return View(requests);
        }

        // 2. دالة موافقة الأدمن على الطلب
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.AdoptionRequests.Include(r => r.Pet).FirstOrDefaultAsync(r => r.Id == id);
            if (request != null && request.Pet != null)
            {
                request.Status = "مقبول";
                request.Pet.IsAdopted = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 3. دالة رفض الأدمن للطلب
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.AdoptionRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = "مرفوض";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}