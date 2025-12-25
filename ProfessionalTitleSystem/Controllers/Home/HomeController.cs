using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Services;
using ProfessionalTitleSystem.Tools;
using System.Collections;
using System.Diagnostics;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class HomeController : Controller
    {
        //数据库
        private readonly SqlServerDbContext _context;

        //日志
        private readonly ILogger<HomeController> _logger;

        //上传文件
        private readonly UploadHelper _uploadHelper;

        //证书生成
        private readonly CertificateGeneratorService _generatorService;

        private readonly IWebHostEnvironment _webHostEnvironment;

        ReturnJsonMessage msg = new ReturnJsonMessage();

        // 构造函数注入数据库上下文

        public HomeController(
            SqlServerDbContext context,
            UploadHelper uploadHelper,
            CertificateGeneratorService generatorService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<HomeController> logger
            )
        {
            _context = context;
            _uploadHelper = uploadHelper;
            _generatorService = generatorService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        //主页
        public async Task<IActionResult>  Index()
        {
            //HttpContext.Session.SetString("realname","唐僧");
            var customers = await _context.Customers.ToListAsync();
            //if (customers != null)
            //{
            //    HttpContext.Session.SetString("json", JsonConvert.SerializeObject(customers));
            //}
            return View(customers);
        }

        //我的申报
        public async Task<IActionResult> Apply()
        {
            List<Customer> customers = await _context.Customers.ToListAsync();

            return View(customers.FirstOrDefault());
        }

        public IActionResult Flowing()
        {
            return View();
        }

        //废弃申报
        public IActionResult Recycle()
        {

            return View();
        }

        //申报流程
        public IActionResult Flow()
        {

            return View();
        }

        //考研能力考评
        public IActionResult Skill()
        {

            return View();
        }

        //教学综合考评
        public IActionResult Teach()
        {

            return View();
        }

        //个人信息
        public async Task<IActionResult> Me()
        {
            PageData mePage = new PageData();
            string? idnumber = User.FindFirst("IDCard")?.Value;
            if (!string.IsNullOrEmpty(idnumber) && !string.IsNullOrWhiteSpace(idnumber))
            {
                //用户
                var user = await _context.UserLists.FirstAsync(u=>u.IdCard==idnumber);

                //事业部
                var businessDepts = await _context.BusinessDepts.ToListAsync();

                var businessOptions = new List<SelectListItem>();
                foreach (var business in businessDepts)
                {
                    SelectListItem item = new SelectListItem { Value = business.BusinessId.ToString(), Text = business.BusinessName };
                    businessOptions.Add(item);
                }

                ViewData["BusinessList"] = new SelectList(businessOptions, "Value", "Text", user.BusinessDeptId); // 选中值

                //学院
                var schoolInfos = await _context.SchoolInfos.ToListAsync();
                var schoolOptions = new List<SelectListItem>();
                foreach (var school in schoolInfos)
                {
                    SelectListItem item = new SelectListItem { Value = school.SchoolId.ToString(), Text = school.SchoolName };
                    schoolOptions.Add(item);
                }

                ViewData["SchoolList"] = new SelectList(schoolOptions, "Value", "Text", user.SchoolId); // 选中值

                //岗位
                var posters = await _context.Posters.ToListAsync();
                var posterOptions = new List<SelectListItem>();
                foreach (var poster in posters)
                {
                    SelectListItem item = new SelectListItem { Value = poster.PosterId.ToString(), Text = poster.PosterName };
                    posterOptions.Add(item);
                }

                ViewData["PosterList"] = new SelectList(posterOptions, "Value", "Text", user.PosterId); // 选中值

                //部门
                var departments = await _context.Departments.ToListAsync();
                var deptOptions = new List<SelectListItem>();
                foreach (var dept in departments)
                {
                    SelectListItem item = new SelectListItem { Value = dept.DeptId.ToString(), Text = dept.DeptName };
                    deptOptions.Add(item);
                }

                ViewData["DeptList"] = new SelectList(deptOptions, "Value", "Text", user.DeptId); // 选中值

                //兼职岗位
                var otherPosters = await _context.Posters.Where(p=>p.PosterId!=user.PosterId).ToListAsync();
                var otherPosterOptions = new List<SelectListItem>();
                otherPosterOptions.Add(new SelectListItem { Value="-1",Text="无"});
                foreach (var poster in otherPosters)
                {
                    SelectListItem item = new SelectListItem { Value = poster.PosterId.ToString(), Text = poster.PosterName };
                    otherPosterOptions.Add(item);
                }

                ViewData["OtherPosterList"] = new SelectList(otherPosterOptions, "Value", "Text", user.OtherPosterId); // 选中值

                //学习经历
                var eduLists = await _context.EducationLists.ToListAsync();
                ViewData["EduList"] = JsonConvert.SerializeObject(eduLists);

                //工作经历
                var workLists = await _context.WorkLists.Where(w => w.UserId != user.UserId).ToListAsync();
                ViewData["WorkLists"] = JsonConvert.SerializeObject(workLists);

                //执教经历
                var teachLists = await _context.TeachLists.Where(w => w.UserId != user.UserId).ToListAsync();
                ViewData["TeachLists"] = JsonConvert.SerializeObject(teachLists);

                //工匠职称列表
                var craftsmans = await _context.CraftsmanTitles.ToListAsync();
                var craftsmansOptions = new List<SelectListItem>();
                craftsmansOptions.Add(new SelectListItem { Value = "-1", Text = "无" });
                foreach (var craftsman in craftsmans)
                {
                    SelectListItem item = new SelectListItem { Value = craftsman.CraftsmanId.ToString(), Text = craftsman.CraftsmanName };
                    craftsmansOptions.Add(item);
                }
                ViewData["CraftsmanList"] = new SelectList(craftsmansOptions, "Value", "Text", user.CraftsmanId); // 选中值


                mePage.BusinessDeptList = businessDepts;
                mePage.SchoolInfoList = schoolInfos;
                mePage.PosterList = posters;
                mePage.DepartmentList = departments;
                mePage.OtherPosterList = otherPosters;
                mePage.User = user;
                mePage.EduListJson = JsonConvert.SerializeObject(eduLists);
                Trace.WriteLine(JsonConvert.SerializeObject(eduLists));
                mePage.WorkListJson = JsonConvert.SerializeObject(workLists);
                mePage.TeachListJson = JsonConvert.SerializeObject(teachLists);

            }
            return View(mePage);
        }

        [HttpPost]
        public async Task<JsonResult> SaveMe(UserList user, IFormFile file)
        {

            try
            {
                //if (file == null || file.Length == 0)
                //{
                //    ModelState.AddModelError("", "未选择工作证照片");
                //    msg.msg = "未选择工作证照片";
                //    return Json(JsonConvert.SerializeObject(msg));
                //}

                // 从文件检测
                if (file != null && file.Length > 0)
                {
                    var detector = new IDPhotoColorDetector();

                    // 检测图片背景是否为白，红，蓝的寸照
                    using var stream = file.OpenReadStream(); // IFormFile
                    var result = detector.DetectFromStream(stream);

                    // 处理检测结果
                    if (result.IsSuccess)
                    {
                        if (result.DetectedType != BackgroundType.Unknown)
                        {
                            Console.WriteLine($"检测结果：{result.DetectedType}");
                            Console.WriteLine($"可信度：{result.Confidence:F1}%");
                        }
                        else
                        {
                            Console.WriteLine(result.ErrorMessage);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"检测失败：{result.ErrorMessage}");
                    }



                    //上传文件，并返回文件路径
                    var imagePath = await _uploadHelper.UploadImageAsync(file, MD5Helper.ComputeMD5( User.FindFirst("UserId").Value), "headpic", 20);
                    user.HeadPic = imagePath;
                }

                //读取已有数据
                var exitingUser = await _context.UserLists.FindAsync(user.UserId);
                if (exitingUser != null)
                {
                    //只更新部分字段
                    //var rowsAffected =_context.UserLists.Where(e => e.UserId == user.UserId)
                    //                                    .ExecuteUpdate(setters => setters
                    //                                    .SetProperty(e => e.BusinessDeptId, user.BusinessDeptId)
                    //                                    .SetProperty(e => e.SchoolId, user.SchoolId)
                                                        
                    //                                    );
                    user.UserType = exitingUser.UserType;
                    user.CreateDat= exitingUser.CreateDat;
                    user.CertificateDate=exitingUser.CertificateDate;
                    user.CertificateNumber=exitingUser.CertificateNumber;
                    //填充非null值数据
                    EntityUpdater.UpdateNotNullProperties<UserList, UserList>(user, exitingUser);
                    //更新数据
                    _context.UserLists.Update(exitingUser);
                    await _context.SaveChangesAsync();

                    msg.stat = true;
                    msg.msg = "保存信息成功！";
                }
               

                return Json(JsonConvert.SerializeObject(msg));
            }
            catch (Exception ex)
            {
                // 记录错误（.NET 8 中需显式捕获，否则进程直接崩溃）
                _logger.LogError(ex, "文件上传崩溃：{Message}", ex.Message);
                ModelState.AddModelError("", $"上传失败：{ex.Message}");
                msg.msg = ex.Message;
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        // 处理证书生成请求
        public IActionResult Book()
        {
            CertificateOptions options = new CertificateOptions();
            if (!ModelState.IsValid)
            {
                return View("../Certificate/Index", options);
            }

            try
            {
                string headpicPath = Path.Combine(_webHostEnvironment.WebRootPath,User.FindFirst("Headpic").Value);
                string yzPath = Path.Combine(_webHostEnvironment.WebRootPath, "bg") + "/yz.png";
                string bgPath= Path.Combine(_webHostEnvironment.WebRootPath, "bg") + "/bg.jpg";
                MemoryStream portraitFile = new MemoryStream();
                System.IO.File.OpenRead(headpicPath).CopyToAsync(portraitFile);
                MemoryStream sealFile = new MemoryStream();
                System.IO.File.OpenRead(yzPath).CopyToAsync(sealFile);
                UserList user = _context.UserLists.FirstOrDefault(u => u.IdCard == User.FindFirst("IDCard").Value);
                //主标题
                options.Title = "新华电脑教育职称证书";
                //姓名
                options.Name = user.RealName;
                //身份证号
                options.IdNumber = user.IdCard;
                //性别
                options.Gender = user.Gender;
                //批准文号
                options.PassNumber = "新教[2025]03号";
                //证书获得日期
                options.CertificateDate = user.CertificateDate.ToString("yyyy年MM月dd日");
                //证书编号
                options.CertificateNumber = user.CertificateNumber;

                options.BackgroundImagePath = bgPath;

                // 生成证书
                var certificatePath = _generatorService.GenerateCertificate(1024, 1449, options, portraitFile, sealFile);

                // 传递证书路径到结果视图
                ViewData["CertificatePath"] = certificatePath;
                return View("../Certificate/Result");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"生成证书时出错: {ex.Message}");
                Trace.WriteLine(ex.Message);
                return View("../Certificate/Index", options);
            }
        }

        public IActionResult Test()
        {
            return View("Test");
        }

        //不支持浏览器
        public IActionResult BrowserNotSupported(string browser)
        {
            ViewData["BrowserName"] = browser;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // 获取错误信息
            var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            // 可以记录错误日志
            if (exceptionHandlerPathFeature?.Error != null)
            {
                // 示例：记录错误（实际项目中建议使用ILogger）
                var errorMessage = exceptionHandlerPathFeature.Error.Message;
            }

            // 传递错误信息到视图
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            ViewData["ExceptionPath"] = exceptionHandlerPathFeature?.Path;
            ViewData["ExceptionMessage"] = exceptionHandlerPathFeature?.Error.Message;

            return View();
        }
    }
}
