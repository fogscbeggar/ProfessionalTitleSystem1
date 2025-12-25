using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using ProfessionalTitleSystem.Tools;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace ProfessionalTitleSystem.Services
{
    public class CertificateGeneratorService
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public CertificateGeneratorService(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// 生成证书并返回保存路径
        /// </summary>
        public string GenerateCertificate(int width,int height,CertificateOptions options, MemoryStream portraitFile, MemoryStream sealFile)
        {
            // 确保上传目录存在
            var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "certificates");
            Directory.CreateDirectory(uploadsFolder);
            
            // 生成唯一文件名
            //var fileName = $"{Guid.NewGuid()}.png";
            var fileName = $"{MD5Helper.ComputeMD5(options.IdNumber)}.png";
            var filePath = Path.Combine(uploadsFolder, fileName);

            // 创建证书
            using (var certificate = CreateCertificateImage(width,height,options, portraitFile, sealFile))
            {
                certificate.Save(filePath, ImageFormat.Png);
            }

            // 返回相对路径
            return $"/certificates/{fileName}";
        }

        /// <summary>
        /// 创建证书图片
        /// </summary>
        private Bitmap CreateCertificateImage(int width, int height,CertificateOptions options, MemoryStream portraitFile, MemoryStream sealFile)
        {
            width = 1024;
            height = 1449;
            var certificate = new Bitmap(width, height);

            using (var graphics = Graphics.FromImage(certificate))
            {
                // 设置绘图质量
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                // 绘制背景
                DrawBackground(graphics, width, height, options);

                // 绘制标题
                DrawTitle(graphics, width, height, options);

                // 绘制姓名
                //DrawName(graphics, width, height, options);

                // 绘制寸照
                if (portraitFile != null && portraitFile.Length > 0)
                {
                    using (var portraitImage = Image.FromStream(portraitFile))
                    {
                        DrawPortrait(graphics, width, height, portraitImage);
                    }
                }

                // 绘制证书内容
                DrawContent(graphics, width, height, options);

                // 绘制印章
                if (sealFile != null && sealFile.Length > 0)
                {
                    using (var sealImage = Image.FromStream(sealFile))
                    {
                        DrawSeal(graphics, width, height, sealImage);
                    }
                }
                else
                {
                    // 如果没有上传印章，绘制默认印章
                    DrawDefaultSeal(graphics, width, height, options.Issuer);
                }

                // 绘制页脚
                DrawFooter(graphics, width, height, options);
            }

            return certificate;
        }

        /// <summary>
        /// 绘制背景
        /// </summary>
        private void DrawBackground(Graphics graphics, int width, int height, CertificateOptions options)
        {
            // 绘制白色背景
            graphics.Clear(Color.White);
            //graphics.Clear(Color.Transparent);
            //string path = Path.Combine(_hostingEnvironment.WebRootPath, "bg");
            //Image image = Image.FromFile(path+@"/bg.jpg");
            //graphics.DrawImage(image, 0,0,width,height);

            // 绘制边框
            using (var pen = new Pen(Color.LightBlue, 3))
            {
                pen.DashStyle = DashStyle.Dash;
                graphics.DrawRectangle(pen, 10, 10, width - 20, height - 20);
            }

            // 如果有背景图，绘制背景图
            if (!string.IsNullOrEmpty(options.BackgroundImagePath))
            {
                var backgroundPath = Path.Combine(_hostingEnvironment.WebRootPath, options.BackgroundImagePath);
                if (File.Exists(backgroundPath))
                {
                    using (var backgroundImage = Image.FromFile(backgroundPath))
                    {
                        graphics.DrawImage(backgroundImage, 0, 0, width, height);
                    }
                }
            }
        }

        /// <summary>
        /// 绘制标题
        /// </summary>
        private void DrawTitle(Graphics graphics, int width, int height, CertificateOptions options)
        {
            using (var font = new Font("微软雅黑", 44, FontStyle.Bold))
            
            using (var brush = new SolidBrush(Color.FromArgb(45,91,168)))
            {
                var titleSize = graphics.MeasureString(options.Title, font);
                var x = (width - titleSize.Width) / 2;
                //var y = height * 0.15f;
                //var x = 172;
                var y = 270;
                graphics.DrawString(options.Title, font, brush, x, y);
            }

            if (!string.IsNullOrEmpty(options.Subtitle))
            {
                using (var font = new Font("微软雅黑", 16, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(160,160,160)))
                {
                    var subtitleSize = graphics.MeasureString(options.Subtitle, font);
                    var x = (width - subtitleSize.Width) / 2;
                    //var y = height * 0.22f;
                    var y = 360;
                    graphics.DrawString(options.Subtitle, font, brush, x, y);
                }
            }
        }

        /// <summary>
        /// 绘制姓名
        /// </summary>
        private void DrawName(Graphics graphics, int width, int height, CertificateOptions options)
        {
            using (var font = new Font("微软雅黑", 24, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                var text = $"{options.Name}";
                var textSize = graphics.MeasureString(text, font);
                //var x = (width - textSize.Width) / 2;
                //var y = height * 0.35f;
                var x= 300;
                var y = 500;
                graphics.DrawString(text, font, brush, x, y);
            }
        }

        /// <summary>
        /// 绘制寸照
        /// </summary>
        private void DrawPortrait(Graphics graphics, int width, int height, Image portraitImage)
        {
            var portraitWidth = 120;
            var portraitHeight = 160;
            //var x = width - portraitWidth - 50;
            //var y = height * 0.25f;
            var x = 700;
            var y = 500;

            // 绘制照片边框
            using (var pen = new Pen(Color.LightGray, 2))
            {
                graphics.DrawRectangle(pen, x - 3, y - 3, portraitWidth + 6, portraitHeight + 6);
            }

            // 绘制照片
            graphics.DrawImage(portraitImage, x, y, portraitWidth, portraitHeight);
        }

        /// <summary>
        /// 绘制证书内容
        /// </summary>
        private void DrawContent(Graphics graphics, int width, int height, CertificateOptions options)
        {
            var y = 490;
            var leftMargin = 230;
            var lineHeight = 60;

            using (var fontBold = new Font("微软雅黑", 16,FontStyle.Bold))
            using (var font = new Font("微软雅黑", 15, FontStyle.Regular))
            using (var brush = new SolidBrush(Color.FromArgb(90, 90, 90)))
            using (var pen = new Pen(brush))
            {
                //// 绘制描述
                //if (!string.IsNullOrEmpty(options.Description))
                //{
                //    var descriptionLines = WrapText(options.Description, font, graphics, width - leftMargin * 3);
                //    foreach (var line in descriptionLines)
                //    {
                //        graphics.DrawString(line, font, brush, leftMargin, y);
                //        y += lineHeight;
                //    }
                //    y += 20;
                //}

                // 绘制详细信息
                //graphics.DrawString($"姓名: {options.Name}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"性别: {options.Gender}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"身份证号: {options.IdNumber}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"职称层级: {options.LevelName}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"职称类别: {options.PosterName}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"审批部门: {options.PassDepartment}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"批准文号: {options.CertificateNumber}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"批准日期: {options.CertificateDate:yyyy年MM月dd日}", font, brush, leftMargin, y);
                //y += lineHeight;

                //graphics.DrawString($"证书编号: {options.CertificateNumber}", font, brush, leftMargin, y);

                DrawTextWithSpacing(graphics, $"姓名", fontBold, brush, leftMargin, y, 40);
                DrawTextWithSpacing(graphics, $": {options.Name}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 420, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"性别", fontBold, brush, leftMargin, y, 40);
                DrawTextWithSpacing(graphics, $": {options.Gender}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 420, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"身份证号", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.IdNumber}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 420, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"职称层级", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.LevelName}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"职称类别", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.PosterName}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"审批部门", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.PassDepartment}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"批准文号", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.PassNumber}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"批准日期", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.CertificateDate}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);
                y += lineHeight;

                DrawTextWithSpacing(graphics, $"证书编号", fontBold, brush, leftMargin, y, 0);
                DrawTextWithSpacing(graphics, $": {options.CertificateNumber}", font, brush, leftMargin + 100, y, 0);
                graphics.DrawLine(pen, leftMargin + 100, y + 30, leftMargin + 500, y + 30);

                //印章审批部门
                DrawTextWithSpacing(graphics, $"{options.PassDepartment}", new Font("微软雅黑", 20, FontStyle.Bold), brush, 650, 1050, 0);
            }
        }

        public void DrawTextWithSpacing(Graphics g, string text, Font font, Brush brush,
                              float x, float y, float spacing)
        {
            // 设置绘图质量
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float currentX = x;

            // 逐个绘制字符并添加间距
            foreach (char c in text)
            {
                // 绘制单个字符
                g.DrawString(c.ToString(), font, brush, currentX, y);

                // 计算当前字符宽度并添加自定义间距
                SizeF charSize = g.MeasureString(c.ToString(), font);
                currentX += charSize.Width + spacing-6;
            }
        }

        /// <summary>
        /// 绘制印章
        /// </summary>
        private void DrawSeal(Graphics graphics, int width, int height, Image sealImage)
        {
            var sealSize = 250;
            //var x = width - sealSize - 80;
            //var y = height - sealSize - 80;
            var x = 600;
            var y = 960;
            graphics.DrawImage(sealImage, x, y, sealSize, sealSize);
        }

        /// <summary>
        /// 绘制默认印章
        /// </summary>
        private void DrawDefaultSeal(Graphics graphics, int width, int height, string issuer)
        {
            var sealSize = 150;
            var centerX = width - sealSize / 2 - 80;
            var centerY = height - sealSize / 2 - 80;

            // 绘制印章外圈
            using (var brush = new SolidBrush(Color.FromArgb(120, 255, 0, 0)))
            using (var pen = new Pen(Color.Red, 2))
            {
                graphics.FillEllipse(brush, centerX - sealSize / 2, centerY - sealSize / 2, sealSize, sealSize);
                graphics.DrawEllipse(pen, centerX - sealSize / 2, centerY - sealSize / 2, sealSize, sealSize);
            }

            // 绘制印章文字
            if (!string.IsNullOrEmpty(issuer))
            {
                using (var font = new Font("宋体", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Red))
                {
                    DrawTextOnArc(graphics, issuer, font, brush, centerX, centerY, sealSize * 0.7f);
                }
            }

            // 绘制五角星
            DrawStar(graphics, centerX, centerY, sealSize / 5);
        }

        /// <summary>
        /// 绘制弧形文字
        /// </summary>
        private void DrawTextOnArc(Graphics graphics, string text, Font font, Brush brush, int centerX, int centerY, float radius)
        {
            float totalAngle = 180;
            float startAngle = 180 - totalAngle / 2;
            float anglePerChar = totalAngle / (text.Length - 1);

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                float angle = (startAngle + i * anglePerChar) * (float)Math.PI / 180;

                float x = centerX + (float)Math.Cos(angle) * radius;
                float y = centerY - (float)Math.Sin(angle) * radius;

                GraphicsState state = graphics.Save();
                graphics.TranslateTransform(x, y);
                graphics.RotateTransform((startAngle + i * anglePerChar) - 90);

                var size = graphics.MeasureString(c.ToString(), font);
                graphics.DrawString(c.ToString(), font, brush, -size.Width / 2, 0);

                graphics.Restore(state);
            }
        }

        /// <summary>
        /// 绘制五角星
        /// </summary>
        private void DrawStar(Graphics graphics, int centerX, int centerY, int radius)
        {
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(Color.Yellow))
            {
                float outerRadius = radius;
                float innerRadius = radius / 2.5f;
                float angle = (float)(Math.PI / 2);

                for (int i = 0; i < 5; i++)
                {
                    float x = centerX + (float)Math.Cos(angle) * outerRadius;
                    float y = centerY - (float)Math.Sin(angle) * outerRadius;

                    if (i == 0)
                        path.AddLine(x, y, x, y);
                    else
                        path.AddLine(x, y, path.PathPoints[path.PathPoints.Length - 1].X,
                                    path.PathPoints[path.PathPoints.Length - 1].Y);

                    angle += (float)(Math.PI * 2 / 10);

                    x = centerX + (float)Math.Cos(angle) * innerRadius;
                    y = centerY - (float)Math.Sin(angle) * innerRadius;
                    path.AddLine(x, y, path.PathPoints[path.PathPoints.Length - 1].X,
                                path.PathPoints[path.PathPoints.Length - 1].Y);

                    angle += (float)(Math.PI * 2 / 10);
                }

                path.CloseAllFigures();
                graphics.FillPath(brush, path);
            }
        }

        /// <summary>
        /// 绘制页脚
        /// </summary>
        private void DrawFooter(Graphics graphics, int width, int height, CertificateOptions options)
        {
            using (var font = new Font("宋体", 10))
            using (var brush = new SolidBrush(Color.Gray))
            {
                var text = "本证书由系统自动生成，电子版本与纸质版本具有同等效力";
                var textSize = graphics.MeasureString(text, font);
                var x = (width - textSize.Width) / 2;
                var y = height - 220;
                graphics.DrawString(text, font, brush, x, y);
            }
        }

        /// <summary>
        /// 文本换行处理
        /// </summary>
        private string[] WrapText(string text, Font font, Graphics graphics, float maxWidth)
        {
            string[] words = text.Split(' ');
            System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>();
            string currentLine = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                string testLine = currentLine + " " + words[i];
                SizeF testSize = graphics.MeasureString(testLine, font);

                if (testSize.Width <= maxWidth)
                {
                    currentLine = testLine;
                }
                else
                {
                    lines.Add(currentLine);
                    currentLine = words[i];
                }
            }

            lines.Add(currentLine);
            return lines.ToArray();
        }
    }

    /// <summary>
    /// 证书选项类
    /// </summary>
    public class CertificateOptions
    {
        static int count = 0;
        public CertificateOptions()
        {
            count++;
        }

        public string Title { get; set; } = "新华电脑教育职称证书";//主标题
        public string Subtitle { get; set; } = "此证表明持证人通过相应职称评审，具备相应专业技术水平";//副标题
        public string Name { get; set; } = "";//姓名
        public string Gender { get; set; } = "男";//性别
        public string IdNumber { get; set; } = "";//身份证号
        public string LevelName { get; set; } = "高级主讲";//当前职称
        public string PosterName { get; set; } = "教师";//岗位
        public string PassDepartment { get; set; }= "新华电脑教育";//审批部门
        public string PassNumber { get; set; } = string.Format("新教[{0}]{1}号",DateTime.Now.Year,count);//批准文号
        public string CertificateDate { get; set; } = DateTime.Now.ToString("yyyy年MM月dd日");//批准日期
        public string CertificateNumber { get; set; } = "";//证书编号
        public string Description { get; set; } = "";//描述
        public string Issuer { get; set; } = "";
        public DateTime IssueDate { get; set; } = DateTime.Now;//日期
        public string BackgroundImagePath { get; set; } = "";//背景图片
    }
}
