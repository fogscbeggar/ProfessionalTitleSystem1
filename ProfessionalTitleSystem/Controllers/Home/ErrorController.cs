using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProfessionalTitleSystem.Tools;

namespace ProfessionalTitleSystem.Controllers.Home
{
    // 允许匿名访问登录页（唯一例外）
    [AllowAnonymous]
    public class ErrorController : Controller
    {// 声明 IWebHostEnvironment 字段
        private readonly IWebHostEnvironment _env;

        private readonly ILogger<HomeController> _logger;

        public ErrorController(ILogger<HomeController> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ChangeBrowser()
        {

            // 检查是否安装
            string chromePath = ChromeChecker. GetChromeInstallationPath();
            if (chromePath != null)
            {
                Console.WriteLine($"检测到Chrome安装在: {chromePath}");

                // 打开Chrome并访问指定网址
                ChromeChecker.OpenChrome("/Home");
            }
            else
            {
                Console.WriteLine("系统中未安装Google Chrome浏览器");
            }

            return View("ChangeBrowser");
        }

        // 处理所有错误
    public IActionResult Index(int? statusCode = null)
    {
        // 获取错误信息
        var errorFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        
        // 记录错误日志
        if (errorFeature?.Error != null)
        {
            _logger.LogError(errorFeature.Error, 
                "发生未处理异常，路径: {Path}", 
                errorFeature.Path);
        }

        // 处理状态码错误
        if (statusCode.HasValue)
        {
            ViewData["StatusCode"] = statusCode.Value;
            ViewData["Message"] = GetErrorMessage(statusCode.Value);
        }
        // 处理服务器异常
        else if (errorFeature?.Error != null)
        {
            ViewData["StatusCode"] = 500;
            ViewData["Message"] = "服务器内部错误";
            // 开发环境显示异常信息
            ViewData["Exception"] = _env.IsDevelopment() ? 
                errorFeature.Error.Message : null;
        }

        return View();
    }

    // 根据状态码返回对应错误信息
    private string GetErrorMessage(int statusCode)
    {
        return statusCode switch
        {
            400 => "请求无效",
            401 => "未授权访问",
            403 => "禁止访问",
            404 => "页面未找到",
            405 => "不允许的方法",
            500 => "服务器内部错误",
            _ => $"发生错误 (状态码: {statusCode})"
        };
    }
    }
}
