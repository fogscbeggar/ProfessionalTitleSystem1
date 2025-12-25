namespace ProfessionalTitleSystem.Tools
{
    /// <summary>
    /// 文件上传帮助类
    /// </summary>
    public class UploadHelper
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        /// <summary>
        /// 允许的图片文件扩展名
        /// </summary>
        private static readonly List<string> AllowedImageExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

        /// <summary>
        /// 允许的文档文件扩展名
        /// </summary>
        private static readonly List<string> AllowedDocumentExtensions = new List<string> { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt" };

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="webHostEnvironment">Web主机环境</param>
        public UploadHelper(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// 上传单个文件
        /// </summary>
        /// <param name="file">要上传的文件</param>
        /// <param name="subDirectory">上传目录的子文件夹</param>
        /// <param name="allowedExtensions">允许的文件扩展名</param>
        /// <param name="maxFileSizeBytes">最大文件大小(字节)</param>
        /// <returns>上传后的文件相对路径</returns>
        public async Task<string> UploadFileAsync(IFormFile file, string subDirectory,string filename,
            List<string> allowedExtensions, long maxFileSizeBytes = 5 * 1024 * 1024)
        {
            // 验证文件是否存在
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("上传的文件不能为空");
            }

            // 验证文件大小
            if (file.Length > maxFileSizeBytes)
            {
                throw new ArgumentException($"文件大小不能超过 {FormatFileSize(maxFileSizeBytes)}");
            }

            // 验证文件扩展名
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new ArgumentException($"不支持的文件类型，允许的类型: {string.Join(", ", allowedExtensions)}");
            }

            // 创建上传目录
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", subDirectory);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 生成唯一文件名
            //var fileName = $"{Guid.NewGuid().ToString("N")}{fileExtension}";
            var fileName = $"{filename}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            // 保存文件
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 返回相对路径
            return Path.Combine("uploads", subDirectory, fileName).Replace("\\", "/");
        }

        /// <summary>
        /// 上传图片文件（专用方法）
        /// </summary>
        /// <param name="imageFile">图片文件</param>
        /// <param name="subDirectory">子目录</param>
        /// <param name="maxFileSizeBytes">最大文件大小，单位M</param>
        /// <returns>图片相对路径</returns>
        public async Task<string> UploadImageAsync(IFormFile imageFile,string filename, string subDirectory = "images",
            long maxFileSizeBytes = 2)
        {
            maxFileSizeBytes = maxFileSizeBytes * 1024 * 1024;
            return await UploadFileAsync(imageFile, subDirectory,filename, AllowedImageExtensions, maxFileSizeBytes);
        }

        /// <summary>
        /// 上传文档文件（专用方法）
        /// </summary>
        /// <param name="documentFile">文档文件</param>
        /// <param name="subDirectory">子目录</param>
        /// <param name="maxFileSizeBytes">最大文件大小</param>
        /// <returns>文档相对路径</returns>
        public async Task<string> UploadDocumentAsync(IFormFile documentFile,string filename, string subDirectory = "documents",long maxFileSizeBytes = 10 * 1024 * 1024)
        {
            return await UploadFileAsync(documentFile, subDirectory,filename, AllowedDocumentExtensions, maxFileSizeBytes);
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="relativePath">文件相对路径</param>
        /// <returns>是否删除成功</returns>
        public bool DeleteFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return false;

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// 格式化文件大小显示
        /// </summary>
        /// <param name="bytes">字节数</param>
        /// <returns>格式化后的大小字符串</returns>
        private static string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} B";
            else if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:F2} KB";
            else
                return $"{bytes / (1024.0 * 1024):F2} MB";
        }
    }
}
