using MariagePhotos.Data;
using MariagePhotos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MariagePhotos.Controllers
{
    public class PhotosController : Controller
    {
        private readonly ApplicationDbContext _context;  // <- ICI ApplicationDbContext (pas AppDbContext)
        private readonly IWebHostEnvironment _env;

        public PhotosController(ApplicationDbContext context, IWebHostEnvironment env)  // <- ICI ApplicationDbContext (pas AppDbContext)
        {
            _context = context;
            _env = env;
        }

        // GET: /Photos/Index?search=xxx
        public async Task<IActionResult> Index(string search)
        {
            var photos = from p in _context.Photos select p;

            if (!string.IsNullOrEmpty(search))
            {
                photos = photos.Where(p => p.Titre.Contains(search));
            }

            var list = await photos.OrderByDescending(p => p.DateUpload).ToListAsync();
            ViewBag.SearchQuery = search;
            return View(list);
        }

        // GET: /Photos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Photos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string titre, IFormFile fichier)
        {
            if (string.IsNullOrEmpty(titre))
            {
                ModelState.AddModelError("Titre", "Le titre est obligatoire");
            }
            if (fichier == null || fichier.Length == 0)
            {
                ModelState.AddModelError("fichier", "Le fichier est obligatoire");
            }
            else
            {
                // Vérifier le type de fichier
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(fichier.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("fichier", "Seuls les fichiers JPG, JPEG, PNG et GIF sont autorisés");
                }

                // Vérifier la taille (max 10MB)
                if (fichier.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("fichier", "Le fichier ne peut pas dépasser 10 MB");
                }
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            // Sauvegarder le fichier dans wwwroot/uploads
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(fichier!.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await fichier.CopyToAsync(stream);
            }

            var photo = new Photo
            {
                Titre = titre,
                NomFichier = uniqueFileName,
                DateUpload = DateTime.Now
            };

            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Photo ajoutée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Photos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo != null)
            {
                string filePath = Path.Combine(_env.WebRootPath, "uploads", photo.NomFichier);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.Photos.Remove(photo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Photo supprimée avec succès !";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Photos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo == null)
            {
                return NotFound();
            }
            return View(photo);
        }
    }
}