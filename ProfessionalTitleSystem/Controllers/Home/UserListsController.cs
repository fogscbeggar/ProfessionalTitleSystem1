using Microsoft.AspNetCore.Mvc;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Tools;
using System.Diagnostics;
using System.Drawing;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class UserListsController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly IUserListService _userListService;

        // 注入服务而非直接注入仓储
        public UserListsController(IUserListService userListService, IWebHostEnvironment webHostEnvironment)
        {
            _userListService = userListService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _userListService.GetAllUserListsAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _userListService.GetUserListByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
