using Microsoft.AspNetCore.Mvc;
using _231915boborolMVCCRUDOPERATION.Models;

namespace _231915boborolMVCCRUDOPERATION.Controllers
{
    /// <summary>
    /// Home Controller - Handles main navigation
    /// </summary>
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirect to Login if not authenticated
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Index", "_231915boborolLOGIN");
            }
            return RedirectToAction("Index", "_231915boborolDASHBOARD");
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
