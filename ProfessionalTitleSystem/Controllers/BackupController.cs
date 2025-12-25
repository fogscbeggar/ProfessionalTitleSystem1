using ProfessionalTitleSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ProfessionalTitleSystem.Controllers
{
    public class BackupController : Controller
    {
        private readonly IDatabaseBackupService _backupService;
        private readonly string _backupPath;
        private readonly string _defaultDatabaseName;

        public BackupController(IDatabaseBackupService backupService, IConfiguration configuration)
        {
            _backupService = backupService;
            _backupPath = configuration["BackupSettings:BackupPath"];
            _defaultDatabaseName = configuration.GetConnectionString("SqlServerConnection")?
                .Split(';')?.FirstOrDefault(s => s.Trim().StartsWith("Database="))?
                .Split('=')[1]?.Trim() ?? "";
        }

        // 显示备份管理页面
        public IActionResult Index()
        {
            ViewData["SqlServerConnection"] = _defaultDatabaseName;
            ViewData["BackupPath"] = _backupPath;
            
            // 获取所有备份文件
            var backupFiles = new List<string>();
            if (Directory.Exists(_backupPath))
            {
                backupFiles = Directory.GetFiles(_backupPath, "*.bak")
                    .Select(Path.GetFileName)
                    .OrderByDescending(f => f)
                    .ToList();
            }
            
            return View(backupFiles);
        }

        // 创建数据库备份
        [HttpPost]
        public IActionResult Create(string databaseName)
        {
            try
            {
                if (string.IsNullOrEmpty(databaseName))
                {
                    return Json(new { success = false, message = "数据库名称不能为空" });
                }

                var result = _backupService.BackupDatabase(databaseName);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"备份失败: {ex.Message}" });
            }
        }

        // 删除备份文件
        [HttpPost]
        public IActionResult Delete(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return Json(new { success = false, message = "文件名不能为空" });
                }

                var filePath = Path.Combine(_backupPath, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    return Json(new { success = true, message = "备份文件已成功删除" });
                }
                else
                {
                    return Json(new { success = false, message = "备份文件不存在" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"删除失败: {ex.Message}" });
            }
        }

        // 下载备份文件
        public IActionResult Download(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return NotFound("文件不存在");
                }

                var filePath = Path.Combine(_backupPath, fileName);
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("文件不存在");
                }

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"下载失败: {ex.Message}");
            }
        }
    }
}
    