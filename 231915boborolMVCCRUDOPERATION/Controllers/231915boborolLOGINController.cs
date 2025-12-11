using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _231915boborolMVCCRUDOPERATION.Models;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Login Controller - 231915boborolLOGIN
    /// Handles user authentication
    /// </summary>
    public class _231915boborolLOGINController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _231915boborolLOGINController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /231915boborolLOGIN
        public IActionResult Index()
        {
            // If already logged in, redirect to dashboard
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "_231915boborolDASHBOARD");
            }
            return View(new LoginViewModel());
        }

        // POST: /231915boborolLOGIN/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Error = "Username and password are required";
                return View("Index", model);
            }

            // Find user by username (FirstName) and password
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.FirstName.ToLower() == model.Username.ToLower() &&
                    u.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View("Index", model);
            }

            // Set session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);

            return RedirectToAction("Index", "_231915boborolDASHBOARD");
        }

        // GET: /231915boborolLOGIN/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
