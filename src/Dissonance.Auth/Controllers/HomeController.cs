/*
 * file: Dissonance.Auth/Controllers/HomeController.cs
 * description: A controller for the home page.
 * dependencies: Microsoft.AspNetCore.Mvc
 * created: 2025-08-29
 */

using Microsoft.AspNetCore.Mvc;

namespace Dissonance.Auth.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
