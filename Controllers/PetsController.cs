using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PETadoptionapp.Models;

namespace PETadoptionapp.Controllers
{
    public class PetsController : Controller
    {
        private readonly PETadoptionappContext _context;

        public PetsController(PETadoptionappContext context)
        {
            _context = context;
        }

        // GET: Pets
        public async Task<IActionResult> Index(string searchString, string petType)
        {
            var pets = from p in _context.Pet select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                pets = pets.Where(s => s.Name.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(petType))
            {
                pets = pets.Where(x => x.Type == petType);
            }

            return View(await pets.ToListAsync());
        }

        // GET: Pets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pet.FirstOrDefaultAsync(m => m.Id == id);
            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // GET: Pets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Type,Age,IsAdopted,Description")] Pet pet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pet);
        }

        // GET: Pets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pet.FindAsync(id);
            if (pet == null)
            {
                return NotFound();
            }
            return View(pet);
        }

        // POST: Pets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,Age,IsAdopted,Description")] Pet pet)
        {
            if (id != pet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PetExists(pet.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pet);
        }

        // GET: Pets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pet.FirstOrDefaultAsync(m => m.Id == id);
            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // POST: Pets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = await _context.Pet.FindAsync(id);
            if (pet != null)
            {
                _context.Pet.Remove(pet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // دالة إرسال طلب التبني الفعّالة للمستخدم العادي (تعديل لتطابق اسم جدول AdoptionRequests)
        // دالة إرسال طلب التبني الفعّالة للمستخدم العادي(تعديل ذكي لمنع الخطأ)
        public async Task<IActionResult> SendRequest(int petId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Users");
            }

            // جلب البريد والاسم المخزنين مؤقتاً أو وضع قيم افتراضية سريعة للطلب
            var newRequest = new AdoptionRequest
            {
                PetId = petId,
                UserId = userId.Value,
                ApplicantName = "مستخدم النظام",
                Email = "user@mail.com",
                Phone = "0900000000",
                RequestDate = DateTime.Now,
                Status = "معلق"
            };

            _context.AdoptionRequests.Add(newRequest);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        private bool PetExists(int id)
        {
            return _context.Pet.Any(e => e.Id == id);
        }
    }
}