using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Tools;
using System.Security.Claims;
using MD5Hash;

namespace ProfessionalTitleSystem.Controllers
{
    // 允许匿名访问登录页（唯一例外）
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly SqlServerDbContext _context;

        ReturnJsonMessage msg = new ReturnJsonMessage();

        public LoginController(SqlServerDbContext context) {
            _context = context;
        }
        // 显示登录页面
        [HttpGet]
        public IActionResult Index(string returnUrl = "/")
        {
            // 记录用户原本想访问的页面，登录后跳回去
            ViewBag.ReturnUrl = returnUrl;

            if (HttpContext.Session.GetString("realname") != null)
            {
                msg.msg = string.Format("{0} 用户，你已登录，即将跳转到主页！", HttpContext.Session.GetString("realname"));
                msg.stat = true;
                return Json(JsonConvert.SerializeObject(msg));
            }
            return View("Login");
        }

        // 处理登录提交（验证账号密码）
        [HttpPost]
        public JsonResult Index(string username, string password, string returnUrl)
        {
            msg.msg = "输入的登录信息有误！";
            if (!(string.IsNullOrEmpty(username)||string.IsNullOrEmpty(password)||string.IsNullOrWhiteSpace(username)||string.IsNullOrWhiteSpace(password)))
            {
                // 加密密码
                //string hashed = SecurePasswordHasher.Hash(password);
                // 存储 hashed 到数据库

                //Trace.WriteLine("123456".GetMD5());


                //var user =_context.UserLists.Where<UserList>(u => u.IdCard == username&&u.PasswordHash== MD5Helper.ComputeMD5(password)&&u.Stat=="正常").FirstOrDefault();
                string md5Pwd = password.GetMD5();
                var user = _context.UserLists.Where<UserList>(u => u.IdCard == username && u.PasswordHash == md5Pwd && u.Stat == "正常").FirstOrDefault();

                // 验证密码
                //bool isCorrect = SecurePasswordHasher.Verify(user.Result.PasswordHash, hashed); // 返回 true
                // 简单验证（实际项目中应从数据库查询）
                if (user!=null) // 测试账号密码
                {
                    // 1. 创建用户身份标识（可添加角色、权限等信息）
                    var claims = new List<Claim> {
                        new Claim("UserId", user.UserId.ToString()),
                        new Claim("RealName", user.RealName),
                        new Claim("IDCard", user.IdCard),
                        new Claim("UserType", user.UserType),//用户类型
                        new Claim("Headpic", user.HeadPic)
                    };
                    //var claims = new List<Claim> { 
                    //    new Claim("UserId", user.UserId.ToString()),
                    //    new Claim("RealName", user.RealName),
                    //    new Claim("IDCard", user.IdCard),
                    //    new Claim(ClaimTypes.Gender, user.Gender),
                    //    new Claim("BusinessDeptId", user.BusinessDeptId.ToString()),
                    //    new Claim("SchoolId", user.SchoolId.ToString()),
                    //    new Claim("Phone", user.Phone),
                    //    new Claim("JoinDate", user.JoinDate==null?"":user.JoinDate.ToString()),
                    //    new Claim("HireDate", user.HireDate==null?"":user.HireDate.ToString()),
                    //    new Claim("PosterId", user.PosterId.ToString()),
                    //    new Claim("OtherPosterId", user.OtherPosterId==null?"":user.OtherPosterId.ToString()),
                    //    new Claim("Email", user.Email),
                    //    new Claim("Pinyin", user.PinYin),
                    //    new Claim("HeadPic", user.HeadPic==null?"":user.HeadPic.ToString()),
                    //    new Claim("Place", user.Place==null?"":user.Place),
                    //    new Claim("UserAddress", user.UserAddress==null?"":user.UserAddress),
                    //    new Claim("UserType", user.UserType),
                    //    new Claim("Stat", user.Stat)
                    //};
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    //HttpContext.Session.SetString("realname",user.RealName);

                    // 2. 颁发登录Cookie（保存登录状态）
                    HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity)
                    );
                    msg.stat = true;
                    msg.msg = string.Format("欢迎 {0} 用户登录职称申报系统！", user.RealName);
                    // 3. 跳回用户原本想访问的页面（默认首页）
                }
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        // 登出功能
        public async Task<JsonResult> Logout()
        {
            ReturnJsonMessage msg = new ReturnJsonMessage();
            await HttpContext.SignOutAsync(); // 清除登录Cookie
            msg.stat = true;
            msg.msg = "退出系统成功";
            return Json(JsonConvert.SerializeObject(msg)); // 登出后返回登录页
        }
    }
}
