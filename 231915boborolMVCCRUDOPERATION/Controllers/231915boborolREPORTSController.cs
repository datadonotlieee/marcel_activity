using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _231915boborolMVCCRUDOPERATION.Models;
using System.Globalization;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Reports Controller - 231915boborolREPORTS
    /// Handles report generation
    /// </summary>
    public class _231915boborolREPORTSController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _231915boborolREPORTSController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /231915boborolREPORTS
        public async Task<IActionResult> Index(string reportType = "all-students", string month = "all")
        {
            // Check authentication
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }

            var students = await _context.Students
                .Include(s => s.Course)
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToListAsync();

            var courses = await _context.Courses
                .Include(c => c.Students)
                .ToListAsync();

            var totalStudents = students.Count;

            // Course reports
            var courseReports = courses.Select(c => new CourseReportViewModel
            {
                CourseId = c.CourseId,
                Description = c.Description,
                StudentCount = c.Students?.Count ?? 0,
                Percentage = totalStudents > 0
                    ? Math.Round((double)(c.Students?.Count ?? 0) / totalStudents * 100, 1)
                    : 0
            }).ToList();

            // Birthday celebrants
            var monthNames = new[] { "January", "February", "March", "April", "May", "June",
                                     "July", "August", "September", "October", "November", "December" };

            var birthdayCelebrants = monthNames.Select((m, index) =>
            {
                var monthNumber = index + 1;
                var monthStudents = students.Where(s => s.Birthday.Month == monthNumber).ToList();
                return new BirthdayCelebrantViewModel
                {
                    Month = m,
                    MonthNumber = monthNumber,
                    Count = monthStudents.Count,
                    Students = monthStudents
                };
            }).ToList();

            var viewModel = new ReportsViewModel
            {
                Students = students,
                Courses = courses,
                CourseReports = courseReports,
                BirthdayCelebrants = birthdayCelebrants,
                ActiveReport = reportType,
                SelectedMonth = month
            };

            return View(viewModel);
        }
    }
}
