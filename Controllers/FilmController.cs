using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmArsiv.Models;

namespace FilmArsiv.Controllers
{
    public class FilmController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FilmController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. LİSTELEME (Read)
        public async Task<IActionResult> Index()
        {
            var filmler = await _context.Filmler.ToListAsync();
            return View(filmler);
        }

        // 2. EKLEME SAYFASI (Create - GET)
        public IActionResult Create()
        {
            return View();
        }

        // 2. EKLEME İŞLEMİ (Create - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Film film, IFormFile? afisDosyası)
        {
            if (ModelState.IsValid)
            {
                if (afisDosyası != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(afisDosyası.FileName);
                    string konum = Path.Combine(wwwRootPath, @"images\", dosyaAdi);

                    using (var fileStream = new FileStream(konum, FileMode.Create))
                    {
                        await afisDosyası.CopyToAsync(fileStream);
                    }
                    film.AfisYolu = dosyaAdi;
                }

                _context.Add(film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(film);
        }

        // 3. GÜNCELLEME SAYFASI (Update - GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var film = await _context.Filmler.FindAsync(id);
            if (film == null) return NotFound();
            return View(film);
        }

        // 3. GÜNCELLEME İŞLEMİ (Update - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Film film, IFormFile? afisDosyası)
        {
            if (id != film.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (afisDosyası != null)
                    {
                        string wwwRootPath = _webHostEnvironment.WebRootPath;
                        string dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(afisDosyası.FileName);
                        string konum = Path.Combine(wwwRootPath, @"images\", dosyaAdi);

                        // Eski resmi silme
                        if (!string.IsNullOrEmpty(film.AfisYolu))
                        {
                            var eskiResimYolu = Path.Combine(wwwRootPath, @"images\", film.AfisYolu);
                            if (System.IO.File.Exists(eskiResimYolu)) System.IO.File.Exists(eskiResimYolu);
                        }

                        using (var fileStream = new FileStream(konum, FileMode.Create))
                        {
                            await afisDosyası.CopyToAsync(fileStream);
                        }
                        film.AfisYolu = dosyaAdi;
                    }

                    _context.Update(film);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Filmler.Any(e => e.Id == film.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(film);
        }

        // 4. SİLME İŞLEMİ (Delete)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var film = await _context.Filmler.FindAsync(id);
            if (film != null)
            {
                // Resmi klasörden de sil
                if (!string.IsNullOrEmpty(film.AfisYolu))
                {
                    var resimYolu = Path.Combine(_webHostEnvironment.WebRootPath, @"images\", film.AfisYolu);
                    if (System.IO.File.Exists(resimYolu)) System.IO.File.Delete(resimYolu);
                }
                _context.Filmler.Remove(film);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}