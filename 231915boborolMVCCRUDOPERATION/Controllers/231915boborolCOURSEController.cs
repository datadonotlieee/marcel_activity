using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _231915boborolMVCCRUDOPERATION.Models;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Course Controller - 231915boborolCOURSE
    /// Handles Course CRUD operations
    /// </summary>
    public class _231915boborolCOURSEController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _231915boborolCOURSEController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /231915boborolCOURSE
        public async Task<IActionResult> Index(string searchTerm)
        {
            // Check authentication
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var query = _context.Courses.Include(c => c.Students).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c => c.Description.Contains(searchTerm));
            }

            var courses = await query.OrderBy(c => c.Description).ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.TotalCount = await _context.Courses.CountAsync();

            return View(courses);
        }

        // GET: /231915boborolCOURSE/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            return View(new _231915boborolCOURSEMODEL());
        }

        // POST: /231915boborolCOURSE/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(_231915boborolCOURSEMODEL course)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Course added successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }

        // GET: /231915boborolCOURSE/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: /231915boborolCOURSE/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, _231915boborolCOURSEMODEL course)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (id != course.CourseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Course updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }

        // POST: /231915boborolCOURSE/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var course = await _context.Courses
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course != null)
            {
                if (course.Students != null && course.Students.Any())
                {
                    TempData["Error"] = "Cannot delete course with enrolled students.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Course deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.CourseId == id);
        }
    }
}
