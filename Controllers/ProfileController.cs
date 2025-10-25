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
                _context.Add(profile);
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

        // GET: /Profiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var profile = await _context.Profiles.FindAsync(id);
            if (profile == null) return NotFound();
            return View(profile);
        }

        // POST: /Profiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Profile profile)
        {
            if (id != profile.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(profile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Profiles.Any(p => p.Id == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(profile);
        }

        // GET: /Profiles/Matches?profileId=1
        public async Task<IActionResult> Matches(int? profileId)
        {
            if (profileId == null) return RedirectToAction(nameof(Index));
            var me = await _context.Profiles.FindAsync(profileId.Value);
            if (me == null) return NotFound();

            var all = await _context.Profiles.Where(p => p.Id != profileId.Value).ToListAsync();
            var myGenres = (me.FavoriteGenres ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(g => g.ToLowerInvariant())
                .ToHashSet();

            var matches = all.Where(other =>
            {
                var locationMatch = string.Equals(other.Location?.Trim(), me.PreferredLocation?.Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(me.Location?.Trim(), other.PreferredLocation?.Trim(), StringComparison.OrdinalIgnoreCase);

                if (!locationMatch) return false;

                var otherGenres = (other.FavoriteGenres ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(g => g.ToLowerInvariant())
                    .ToHashSet();

                return myGenres.Overlaps(otherGenres);
            }).ToList();

            ViewBag.Me = me;
            return View(matches);
        }
    }
}