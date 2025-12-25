using Microsoft.AspNetCore.Mvc;

namespace ProfessionalTitleSystem.Controllers.Admin
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Notice()
        {
            return View();
        }

        public IActionResult Certificate()
        {
            return View("Certificate");
        }

        public IActionResult WaitReview()
        {
            return View("WaitReview");
        }

        public IActionResult DetailReview()
        {
            return View("DetailReview");
        }


    }
}
