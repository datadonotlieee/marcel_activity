using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _231915boborolMVCCRUDOPERATION.Models;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Dashboard Controller - 231915boborolDASHBOARD
    /// Displays dashboard with statistics
    /// </summary>
    public class _231915boborolDASHBOARDController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _231915boborolDASHBOARDController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /231915boborolDASHBOARD
        public async Task<IActionResult> Index()
        {
            // Check authentication
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var totalStudents = await _context.Students.CountAsync();
            var totalCourses = await _context.Courses.CountAsync();
            var maleStudents = await _context.Students.CountAsync(s => s.Gender == "Male");
            var femaleStudents = await _context.Students.CountAsync(s => s.Gender == "Female");

            var courses = await _context.Courses
                .Include(c => c.Students)
                .ToListAsync();

            var colors = new[] { "#3b82f6", "#22c55e", "#f59e0b", "#06b6d4", "#ec4899" };

            var studentsPerCourse = courses.Select((c, index) => new CourseStatViewModel
            {
                Name = GetCourseAbbreviation(c.Description),
                FullName = c.Description,
                Value = c.Students?.Count ?? 0,
                Percentage = totalStudents > 0 ? Math.Round((double)(c.Students?.Count ?? 0) / totalStudents * 100, 1) : 0,
                Color = colors[index % colors.Length]
            }).ToList();

            var viewModel = new DashboardViewModel
            {
                TotalStudents = totalStudents,
                TotalCourses = totalCourses,
                MaleStudents = maleStudents,
                FemaleStudents = femaleStudents,
                MalePercentage = totalStudents > 0 ? Math.Round((double)maleStudents / totalStudents * 100, 1) : 0,
                FemalePercentage = totalStudents > 0 ? Math.Round((double)femaleStudents / totalStudents * 100, 1) : 0,
                StudentsPerCourse = studentsPerCourse,
                GenderDistribution = new List<GenderStatViewModel>
                {
                    new() { Name = "Male", Count = maleStudents, Color = "#06b6d4" },
                    new() { Name = "Female", Count = femaleStudents, Color = "#ec4899" }
                },
                UserName = HttpContext.Session.GetString("UserName") ?? "Admin"
            };

            return View(viewModel);
        }

        private static string GetCourseAbbreviation(string description)
        {
            // Extract abbreviation from course description
            var words = description.Split(' ');
            if (words.Length >= 4)
            {
                var lastWord = words[^1];
                // Get first letters: BS + first letter of last word + second consonant
                if (lastWord.Length >= 2)
                {
                    return "BS" + lastWord.Substring(0, 2).ToUpper();
                }
            }
            return string.Concat(words.Where(w => w.Length > 0).Select(w => char.ToUpper(w[0])));
        }
    }
}
