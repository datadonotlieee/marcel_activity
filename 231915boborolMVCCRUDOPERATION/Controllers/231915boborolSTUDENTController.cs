using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _231915boborolMVCCRUDOPERATION.Models;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Student Controller - 231915boborolSTUDENT
    /// Handles Student CRUD operations
    /// </summary>
    public class _231915boborolSTUDENTController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _231915boborolSTUDENTController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /231915boborolSTUDENT
        public async Task<IActionResult> Index(string searchTerm, int? courseFilter)
        {
            // Check authentication
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var query = _context.Students.Include(s => s.Course).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s =>
                    s.FirstName.Contains(searchTerm) ||
                    s.LastName.Contains(searchTerm));
            }

            // Apply course filter
            if (courseFilter.HasValue && courseFilter > 0)
            {
                query = query.Where(s => s.CourseId == courseFilter);
            }

            var students = await query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync();
            var courses = await _context.Courses.ToListAsync();

            ViewBag.Courses = courses;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CourseFilter = courseFilter;
            ViewBag.TotalCount = await _context.Students.CountAsync();

            return View(students);
        }

        // GET: /231915boborolSTUDENT/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: /231915boborolSTUDENT/Create
        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var viewModel = new StudentFormViewModel
            {
                Student = new _231915boborolSTUDENTMODEL(),
                Courses = await _context.Courses.ToListAsync(),
                IsEdit = false
            };

            return View(viewModel);
        }

        // POST: /231915boborolSTUDENT/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentFormViewModel viewModel)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (ModelState.IsValid)
            {
                _context.Add(viewModel.Student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student added successfully!";
                return RedirectToAction(nameof(Index));
            }

            viewModel.Courses = await _context.Courses.ToListAsync();
            viewModel.IsEdit = false;
            return View(viewModel);
        }

        // GET: /231915boborolSTUDENT/Edit/5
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

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var viewModel = new StudentFormViewModel
            {
                Student = student,
                Courses = await _context.Courses.ToListAsync(),
                IsEdit = true
            };

            return View(viewModel);
        }

        // POST: /231915boborolSTUDENT/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentFormViewModel viewModel)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            if (id != viewModel.Student.StudentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(viewModel.Student);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Student updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(viewModel.Student.StudentId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            viewModel.Courses = await _context.Courses.ToListAsync();
            viewModel.IsEdit = true;
            return View(viewModel);
        }

        // POST: /231915boborolSTUDENT/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }
}
