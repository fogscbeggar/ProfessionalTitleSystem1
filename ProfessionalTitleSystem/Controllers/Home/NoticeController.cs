using Microsoft.AspNetCore.Mvc;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class NoticeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        //我的消息
        public IActionResult Info()
        {

            return View();
        }
    }
}
