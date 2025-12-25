using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ProfessionalTitleSystem.Controllers.Home;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Services;
using ProfessionalTitleSystem.Tools;
using System.Diagnostics;

namespace ProfessionalTitleSystem.Controllers.Admin
{
    public class TeacherController : Controller
    {
        //配置
        private readonly IConfiguration _configuration;

        //数据库
        private readonly SqlServerDbContext _context;

        //日志
        private readonly ILogger<TeacherController> _logger;

        //上传文件
        private readonly UploadHelper _uploadHelper;


        //证书生成
        private readonly CertificateGeneratorService _generatorService;

        private readonly IWebHostEnvironment _webHostEnvironment;

        ReturnJsonMessage msg = new ReturnJsonMessage();

        // 构造函数注入数据库上下文

        public TeacherController(
            IConfiguration configuration,
            SqlServerDbContext context,
            UploadHelper uploadHelper,
            CertificateGeneratorService generatorService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<TeacherController> logger
            )
        {
            _configuration=configuration;
            _context = context;
            _uploadHelper = uploadHelper;
            _generatorService = generatorService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<ViewResult> Index()
        {
            //事业部
            var businessDepts = await _context.BusinessDepts.ToListAsync();

            var businessOptions = new List<SelectListItem>();
            foreach (var business in businessDepts)
            {
                SelectListItem item = new SelectListItem { Value = business.BusinessId.ToString(), Text = business.BusinessName };
                businessOptions.Add(item);
            }

            ViewData["BusinessList"] = new SelectList(businessOptions, "Value", "Text"); // 选中值

            //学院
            var schoolInfos = await _context.SchoolInfos.ToListAsync();
            var schoolOptions = new List<SelectListItem>();
            foreach (var school in schoolInfos)
            {
                SelectListItem item = new SelectListItem { Value = school.SchoolId.ToString(), Text = school.SchoolName };
                schoolOptions.Add(item);
            }

            ViewData["SchoolList"] = new SelectList(schoolOptions, "Value", "Text"); // 选中值

            //岗位
            var posters = await _context.Posters.ToListAsync();
            var posterOptions = new List<SelectListItem>();
            foreach (var poster in posters)
            {
                SelectListItem item = new SelectListItem { Value = poster.PosterId.ToString(), Text = poster.PosterName };
                posterOptions.Add(item);
            }

            ViewData["PosterList"] = new SelectList(posterOptions, "Value", "Text"); // 选中值

            //部门
            var departments = await _context.Departments.ToListAsync();
            var deptOptions = new List<SelectListItem>();
            foreach (var dept in departments)
            {
                SelectListItem item = new SelectListItem { Value = dept.DeptId.ToString(), Text = dept.DeptName };
                deptOptions.Add(item);
            }

            ViewData["DeptList"] = new SelectList(deptOptions, "Value", "Text"); // 选中值

            //兼职岗位
            var otherPosters = await _context.Posters.Where(p => p.PosterId != int.Parse(posterOptions.First().Value)).ToListAsync();
            var otherPosterOptions = new List<SelectListItem>();
            otherPosterOptions.Add(new SelectListItem { Value = "-1", Text = "无" });
            foreach (var poster in otherPosters)
            {
                SelectListItem item = new SelectListItem { Value = poster.PosterId.ToString(), Text = poster.PosterName };
                otherPosterOptions.Add(item);
            }

            ViewData["OtherPosterList"] = new SelectList(otherPosterOptions, "Value", "Text"); // 选中值

            PageData mePage = new PageData();
            mePage.BusinessDeptList = businessDepts;
            mePage.SchoolInfoList = schoolInfos;
            mePage.PosterList = posters;
            mePage.DepartmentList = departments;
            mePage.OtherPosterList = otherPosters;

            return View("/Views/Admin/Teacher.cshtml",mePage);
        }

        public ViewResult AddTeacher()
        {
            return View("AddTeacher");
        }

        [HttpPost]
        public async Task<JsonResult> AddTeacher(UserList teacherModel)
        {
            if (teacherModel != null)
            {
                _context.UserLists.Add(teacherModel);
                int res = await _context.SaveChangesAsync();
                if (res == 1)
                {
                    msg.stat = true;
                    msg.msg = "添加数据成功！";
                    msg.content = "添加学习经历成功";
                }
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        public async Task<IActionResult> DelTeacher(int? id)
        {
            if (id != null)
            {
                var entity = await _context.UserLists.FindAsync(id);
                if (entity != null)
                {
                    _context.UserLists.Remove(entity);
                    //var res = await _context.SaveChangesAsync();
                    //if (res == 1)
                    //{
                    //    msg.stat = true;
                    //    msg.msg = "操作成功！";
                    //    msg.content = "删除学习经历成功！";
                    //}
                }

            }
            Trace.WriteLine(JsonConvert.SerializeObject(msg));
            return Ok(JsonConvert.SerializeObject(msg));
        }
        public async Task<ViewResult> EditTeacher(int? id)
        {
            var teacher = new UserList();
            if (id != null)
            {
                teacher = await _context.UserLists.FindAsync(id);
            }
            return View("EditTeacher", teacher);
        }

        [HttpPost]
        public async Task<JsonResult> EditTeacher(UserList teacherModel)
        {
            if (teacherModel != null)
            {
                //读取已有数据
                var exitingTeacher = await _context.UserLists.FindAsync(teacherModel.UserId);
                if (exitingTeacher != null)
                {
                    //填充非null值数据
                    EntityUpdater.UpdateNotNullProperties(teacherModel, exitingTeacher);
                    //更新数据
                    _context.UserLists.Update(exitingTeacher);
                    var res = await _context.SaveChangesAsync();
                    if (res == 1)
                    {
                        msg.stat = true;
                        msg.msg = "添加数据成功！";
                        msg.content = "添加学习经历成功";
                    }
                }

            }
            return Json(JsonConvert.SerializeObject(msg));
        }


        [HttpGet]
        public async Task<JsonResult> ResetPwd(int? id)
        {
            if(id != null)
            {
                var entity = await _context.UserLists.FindAsync(id);
                if(entity != null)
                {
                    entity.PasswordHash =  MD5Helper.ComputeMD5(_configuration.GetValue<string>("Reset"));
                    //更新数据
                    _context.UserLists.Update(entity);
                    var res = await _context.SaveChangesAsync();
                    if(res == 1)
                    {
                        msg.stat = true;
                        msg.msg = "操作成功！";
                        msg.content = "成功重置密码为：123456！";
                    }
                }
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        [HttpGet]
        public async Task<IActionResult> FindTeacher(int pageSize,int pageNum)
        {
            //学习经历
            var teacherLists = await _context.UserLists
                .Include(b=>b.BusinessDept)
                .Include(s=>s.SchoolInfo)
                .Include(d=>d.Department)
                .Include(p=>p.Poster)
                .Include(o=>o.OtherPoster)
                .Include(l=>l.TitleLevel)
                .OrderByDescending(t=>t.JoinDate).ToListAsync();
            if (teacherLists == null || teacherLists.Count <= 0)
            {
                return Ok(new
                {
                    code = 0,       // 非0表示失败
                    msg = "获取教师列表失败！",
                    count = 0,
                    data = teacherLists
                });
            }


            return Ok(new
            {
                code = 0,       // 非0表示失败
                msg = "",
                count = teacherLists.Count,
                data = teacherLists
            });
        }

        //多文件上传并返回文件名列表
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFiles()
        {
            try
            {
                var files = Request.Form.Files;
                if (files.Count == 0)
                {
                    return Json(new { code = 1, msg = "请选择文件" });
                }

                // 上传目录：wwwroot/uploads/yyyyMMdd
                var uploadDate = DateTime.Now.ToString("yyyyMMdd");
                var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", uploadDate);

                // 创建目录（如果不存在）
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // 存储上传成功的文件名列表
                var uploadedFiles = new List<string>();

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        // 生成唯一文件名（避免冲突）
                        var fileExtension = Path.GetExtension(file.FileName);
                        var fileName = $"{Guid.NewGuid()}{fileExtension}";
                        var fullPath = Path.Combine(uploadPath, fileName);

                        // 保存文件
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // 保存相对路径和原始文件名
                        //uploadedFiles.Add($"{uploadDate}/{fileName}|{file.FileName}");
                        uploadedFiles.Add($"/uploads/{uploadDate}/{fileName}");
                    }
                }

                // 返回成功信息和文件名列表
                return Json(new
                {
                    code = 0,
                    msg = $"成功上传 {uploadedFiles.Count} 个文件",
                    data = new { files = uploadedFiles }
                });
            }
            catch (Exception ex)
            {
                return Json(new { code = 1, msg = $"上传失败：{ex.Message}" });
            }
        }


        [HttpGet]
        public IActionResult DelFile(string? filename)
        {
            if (filename != null)
            {

            }
            return Ok(new
            {
                code = 0
            });
        }

    }
}
