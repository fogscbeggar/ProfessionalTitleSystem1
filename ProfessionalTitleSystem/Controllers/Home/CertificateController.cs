using Microsoft.AspNetCore.Mvc;
using ProfessionalTitleSystem.Services;

namespace ProfessionalTitleSystem.Controllers.Home
{
    public class CertificateController : Controller
    {
        private readonly CertificateGeneratorService _generatorService;

        public CertificateController(CertificateGeneratorService generatorService)
        {
            _generatorService = generatorService;
        }

        // 显示证书生成表单
        public IActionResult Index()
        {
            return View(new CertificateOptions
            {
                IssueDate = DateTime.Now
            });
        }

        // 处理证书生成请求
        [HttpPost]
        public IActionResult Generate(
            CertificateOptions options,
            IFormFile portraitFile,
            IFormFile sealFile)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", options);
            }

            try
            {
                // 生成证书
                //var certificatePath = _generatorService.GenerateCertificate(1024, 1449,options, portraitFile, sealFile);

                //// 传递证书路径到结果视图
                //ViewData["CertificatePath"] = certificatePath;
                return View("Result");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"生成证书时出错: {ex.Message}");
                return View("Index", options);
            }
        }
    }
}
