using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DatingApp.Models;
using DatingApp.Data;

namespace DatingApp.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Profiles
        public async Task<IActionResult> Index(int? currentId)
        {
            var profiles = await _context.Profiles.ToListAsync();
            ViewBag.CurrentId = currentId;
            return View(profiles);
        }

        // GET: /Profiles/Create
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Profile profile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(profile)
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(profile);
        }

        // GET: /Profiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var profile = await _context.Profiles.FindAsync(id);
            if (profile == null) return NotFound();
            return View(profile);
        }
    }
}