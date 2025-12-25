using Microsoft.AspNetCore.Mvc;

namespace ProfessionalTitleSystem.Controllers.Admin
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult BusinessDept()
        {
            return View("BusinessDept");
        }

        public IActionResult School()
        {
            return View();
        }

        public IActionResult Dept()
        {
            return View();
        }

        public IActionResult Poster()
        {
            return View();
        }

        public IActionResult Level()
        {
            return View();
        }

        public IActionResult Site()
        {
            return View();
        }
    }
}
