using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Services;
using ProfessionalTitleSystem.Tools;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class WorkController : Controller
    {
        //数据库
        private readonly SqlServerDbContext _context;

        //日志
        private readonly ILogger<WorkController> _logger;

        //上传文件
        private readonly UploadHelper _uploadHelper;

        private readonly IWebHostEnvironment _webHostEnvironment;

        ReturnJsonMessage msg = new ReturnJsonMessage();

        // 构造函数注入数据库上下文

        public WorkController(
            SqlServerDbContext context,
            UploadHelper uploadHelper,
            CertificateGeneratorService generatorService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<WorkController> logger
            )
        {
            _context = context;
            _uploadHelper = uploadHelper;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public ViewResult AddWork()
        {
            return View("AddWork");
        }

        [HttpPost]
        public async Task<JsonResult> AddWork(int userid, WorkList workModel)
        {
            if (workModel != null)
            {
                _context.WorkLists.Add(workModel);
                int res = await _context.SaveChangesAsync();
                if (res==1)
                {
                    msg.stat = true;
                    msg.msg = "添加数据成功！";
                    msg.content = "添加工作经历成功";
                }
            }
            return Json(JsonConvert.SerializeObject(msg));
        }

        public async Task<IActionResult> DelWork(int? id)
        {
            if (id != null)
            {
                var entity = await _context.WorkLists.FindAsync(id);
                if (entity != null)
                {
                    _context.WorkLists.Remove(entity);
                    //var res = await _context.SaveChangesAsync();
                    //if (res == 1)
                    //{
                    //    msg.stat = true;
                    //    msg.msg = "操作成功！";
                    //    msg.content = "删除工作经历成功！";
                    //}
                }

            }
            Trace.WriteLine(JsonConvert.SerializeObject(msg));
            return Ok(JsonConvert.SerializeObject(msg));
        }
        public async Task< ViewResult> EditWork(int? id)
        {
            var work=new WorkList();
            if (id != null)
            {
                work = await _context.WorkLists.FindAsync(id);
            }
            return View("EditWork", work);
        }

        [HttpPost]
        public async Task<JsonResult> EditWork(int userid, WorkList worlModel)
        {
            if (worlModel != null)
            {
                //读取已有数据
                var exitingWork = await _context.WorkLists.FindAsync(worlModel.Id);
                if (exitingWork != null)
                {
                    //填充非null值数据
                    EntityUpdater.UpdateNotNullProperties(worlModel, exitingWork);
                    //更新数据
                    _context.WorkLists.Update(exitingWork);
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

        public async Task<IActionResult> ViewWork(int? id)
        {

            return View("ViewWork", JsonConvert.SerializeObject(msg));
        }

        [HttpGet]
        public async Task<IActionResult> FindWork(int uid,int page,int limit)
        {
            //工作经历
            var workLists = await _context.WorkLists
                .Where(w=>w.UserId==uid)
                .Skip((page - 1) * limit)  // 跳过前面页的数据
                .Take(limit)
                .OrderBy(w=>w.StartDate)
                .OrderBy(w=>w.EndDate)
                .ToListAsync();
            int rowsCount = await _context.WorkLists.CountAsync();
            if (workLists == null || workLists.Count <= 0)
            {
                return Ok(new
                {
                    code = 0,       // 非0表示失败
                    msg = "获取工作列表失败！",
                    count = 0,
                    data = workLists
                });
            }

            return Ok(new
            {
                code = 0,       // 非0表示失败
                msg = "",
                count = rowsCount,
                data = workLists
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
