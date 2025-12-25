using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Services;
using ProfessionalTitleSystem.Tools;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Threading.Tasks;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class EduController : Controller
    {
        //数据库
        private readonly SqlServerDbContext _context;

        //日志
        private readonly ILogger<EduController> _logger;

        //上传文件
        private readonly UploadHelper _uploadHelper;


        //证书生成
        private readonly CertificateGeneratorService _generatorService;

        private readonly IWebHostEnvironment _webHostEnvironment;

        ReturnJsonMessage msg = new ReturnJsonMessage();

        // 构造函数注入数据库上下文

        public EduController(
            SqlServerDbContext context,
            UploadHelper uploadHelper,
            CertificateGeneratorService generatorService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<EduController> logger
            )
        {
            _context = context;
            _uploadHelper = uploadHelper;
            _generatorService = generatorService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<ViewResult> AddEdu()
        {
            //学历
            var eduLevellist = await _context.EducationLevels.ToListAsync();
            var eduLevelOptions = new List<SelectListItem>();
            foreach (var e in eduLevellist)
            {
                SelectListItem item = new SelectListItem { Value = e.Id.ToString(), Text = e.EducationName };
                eduLevelOptions.Add(item);
            }
            ViewData["EduLevelList"] = new SelectList(eduLevelOptions, "Value", "Text"); // 选中值
            return View("AddEdu");
        }

        [HttpPost]
        public async Task<JsonResult> AddEdu(int userid, EducationList eduModel)
        {
            if (eduModel != null)
            {
                _context.EducationLists.Add(eduModel);
                int res = await _context.SaveChangesAsync();
                if (res==1)
                {
                    msg.stat = true;
                    msg.msg = "添加数据成功！";
                    msg.content = "添加学习经历成功";
                }
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        public async Task<IActionResult> DelEdu(int? id)
        {
            if (id != null)
            {
                var entity = await _context.EducationLists.FindAsync(id);
                if (entity != null)
                {
                    _context.EducationLists.Remove(entity);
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
        public async Task< ViewResult> EditEdu(int? id)
        {
            var edu=new EducationList();
            if (id != null)
            {
                edu=await _context.EducationLists.FindAsync(id);
                if (edu != null)
                {
                    //学历
                    var eduLevellist = await _context.EducationLevels.ToListAsync();
                    var eduLevelOptions = new List<SelectListItem>();
                    foreach (var e in eduLevellist)
                    {
                        SelectListItem item = new SelectListItem { Value = e.EducationName, Text = e.EducationName };
                        eduLevelOptions.Add(item);
                    }

                    ViewData["EduLevelList"] = new SelectList(eduLevelOptions, "Value", "Text", edu.EducationName.Trim()); // 选中值

                }

                edu = await _context.EducationLists.FindAsync(id);
            }
            return View("EditEdu",edu);
        }

        [HttpPost]
        public async Task<JsonResult> EditEdu(int userid, EducationList eduModel)
        {
            if (eduModel != null)
            {
                //读取已有数据
                var exitingEdu = await _context.EducationLists.FindAsync(eduModel.Id);
                if (exitingEdu != null)
                {
                    //填充非null值数据
                    EntityUpdater.UpdateNotNullProperties(eduModel, exitingEdu);
                    //更新数据
                    _context.EducationLists.Update(exitingEdu);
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

        public async Task<IActionResult> ViewEdu(int? id)
        {

            return View("ViewEdu", JsonConvert.SerializeObject(msg));
        }

        [HttpGet]
        public async Task<IActionResult> FindEdu(int uid,int page,int limit)
        {
            //学习经历
            var eduLists = await _context.EducationLists
                .Where(e=>e.UserId==uid)
                .Skip((page - 1) * limit)  // 跳过前面页的数据
                .Take(limit)
                .OrderBy(e=>e.ItemSort)
                .ToListAsync();
            int rowsCount = await _context.EducationLists.CountAsync();
            if(eduLists==null || eduLists.Count <= 0)
            {
                return Ok(new
                {
                    code = 0,       // 非0表示失败
                    msg = "获取学习列表失败！",
                    count = 0,
                    data = eduLists
                });
            }

            return Ok(new
            {
                code = 0,       // 非0表示失败
                msg = "",
                count = rowsCount,
                data = eduLists
            });
        }

        public async Task<IActionResult> GetEducationLevel(int? id)
        {
            if (id != null)
            {
                var entity = await _context.EducationLevels.FindAsync(id);
                if (entity != null)
                {
                    return Ok(JsonConvert.SerializeObject(entity));
                }

            }
            return Ok(JsonConvert.SerializeObject(msg));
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
