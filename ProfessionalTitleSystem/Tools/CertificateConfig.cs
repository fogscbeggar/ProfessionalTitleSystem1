using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ProfessionalTitleSystem.Tools
{
    /// <summary>
    /// 证书生成器配置类，用于设置证书的各项参数
    /// </summary>
    public class CertificateConfig
    {
        // 证书基本信息
        public string Title { get; set; } = "证书";
        public string Subtitle { get; set; } = "";
        public string Name { get; set; } = "";
        public string IdNumber { get; set; } = "";
        public string IssueDate { get; set; } = DateTime.Now.ToString("yyyy年MM月dd日");
        public string CertificateNumber { get; set; } = "";
        public string Description { get; set; } = "";
        public string Issuer { get; set; } = "";

        // 图片资源
        public Image BackgroundImage { get; set; }
        public Image PortraitImage { get; set; }
        public Image SealImage { get; set; }

        // 尺寸设置
        public int Width { get; set; } = 1024;
        public int Height { get; set; } = 1449;

        // 字体设置
        public Font TitleFont { get; set; } = new Font("微软雅黑", 28, FontStyle.Bold);
        public Font SubtitleFont { get; set; } = new Font("微软雅黑", 16, FontStyle.Italic);
        public Font NameFont { get; set; } = new Font("微软雅黑", 22, FontStyle.Bold);
        public Font ContentFont { get; set; } = new Font("宋体", 12);
        public Font FooterFont { get; set; } = new Font("宋体", 10);

        // 颜色设置
        public Color TitleColor { get; set; } = Color.DarkBlue;
        public Color SubtitleColor { get; set; } = Color.Gray;
        public Color TextColor { get; set; } = Color.Black;

        // 位置设置（百分比，相对于证书宽度和高度）
        public float TitleX { get; set; } = 0.5f;  // 居中
        public float TitleY { get; set; } = 0.15f;
        public float SubtitleX { get; set; } = 0.5f;
        public float SubtitleY { get; set; } = 0.22f;
        public float NameX { get; set; } = 0.5f;
        public float NameY { get; set; } = 0.35f;
        public float PortraitX { get; set; } = 0.75f;
        public float PortraitY { get; set; } = 0.25f;
        public float PortraitWidth { get; set; } = 0.15f;
        public float PortraitHeight { get; set; } = 0.2f;
        public float ContentY { get; set; } = 0.45f;
        public float SealX { get; set; } = 0.7f;
        public float SealY { get; set; } = 0.7f;
        public float SealSize { get; set; } = 0.15f;
        public float FooterY { get; set; } = 0.9f;
    }

    /// <summary>
    /// 证书生成器工具类
    /// </summary>
    public class CertificateGenerator : IDisposable
    {
        private readonly CertificateConfig _config;
        private Bitmap _certificate;
        private Graphics _graphics;
        private bool _disposed = false;

        /// <summary>
        /// 初始化证书生成器
        /// </summary>
        /// <param name="config">证书配置</param>
        public CertificateGenerator(CertificateConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            InitializeCanvas();
        }

        /// <summary>
        /// 初始化画布
        /// </summary>
        private void InitializeCanvas()
        {
            // 创建证书位图
            _certificate = new Bitmap(_config.Width, _config.Height);
            _graphics = Graphics.FromImage(_certificate);

            // 设置绘图质量
            _graphics.SmoothingMode = SmoothingMode.HighQuality;
            _graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            _graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // 绘制背景
            if (_config.BackgroundImage != null)
            {
                _graphics.DrawImage(_config.BackgroundImage, 0, 0, _config.Width, _config.Height);
            }
            else
            {
                // 如果没有背景图，使用白色背景
                _graphics.Clear(Color.White);
                // 绘制边框
                using (var pen = new Pen(Color.LightGray, 2))
                {
                    _graphics.DrawRectangle(pen, 10, 10, _config.Width - 20, _config.Height - 20);
                }
            }
        }

        /// <summary>
        /// 生成证书
        /// </summary>
        /// <returns>生成的证书图片</returns>
        public Bitmap Generate()
        {
            // 绘制标题
            DrawCenteredText(_config.Title, _config.TitleFont, _config.TitleColor,
                            _config.TitleX, _config.TitleY);

            // 绘制副标题
            if (!string.IsNullOrEmpty(_config.Subtitle))
            {
                DrawCenteredText(_config.Subtitle, _config.SubtitleFont, _config.SubtitleColor,
                                _config.SubtitleX, _config.SubtitleY);
            }

            // 绘制姓名
            DrawCenteredText($"{_config.Name}", _config.NameFont, _config.TextColor,
                            _config.NameX, _config.NameY);

            // 绘制寸照
            if (_config.PortraitImage != null)
            {
                int portraitWidth = (int)(_config.Width * _config.PortraitWidth);
                int portraitHeight = (int)(_config.Height * _config.PortraitHeight);
                int x = (int)(_config.Width * _config.PortraitX) - portraitWidth / 2;
                int y = (int)(_config.Height * _config.PortraitY);
                //int x = 700;
                //int y = 500;

                // 绘制照片边框
                using (var pen = new Pen(Color.LightGray, 1))
                {
                    _graphics.DrawRectangle(pen, x - 2, y - 2, portraitWidth + 4, portraitHeight + 4);
                }

                // 绘制照片
                _graphics.DrawImage(_config.PortraitImage, x, y, portraitWidth, portraitHeight);
            }

            // 绘制内容
            DrawContent();

            // 绘制印章
            if (_config.SealImage != null)
            {
                int sealSize = (int)(Math.Min(_config.Width, _config.Height) * _config.SealSize);
                int x = (int)(_config.Width * _config.SealX) - sealSize / 2;
                int y = (int)(_config.Height * _config.SealY) - sealSize / 2;
                _graphics.DrawImage(_config.SealImage, x, y, sealSize, sealSize);
            }
            else
            {
                // 如果没有提供印章图片，绘制一个简单的印章
                DrawSimpleSeal();
            }

            // 绘制页脚
            DrawFooter();

            return new Bitmap(_certificate); // 返回副本，防止外部修改
        }

        /// <summary>
        /// 绘制居中文字
        /// </summary>
        private void DrawCenteredText(string text, Font font, Color color, float xPercent, float yPercent)
        {
            if (string.IsNullOrEmpty(text)) return;

            var size = _graphics.MeasureString(text, font);
            float x = _config.Width * xPercent - size.Width / 2;
            float y = _config.Height * yPercent;

            _graphics.DrawString(text, font, new SolidBrush(color), x, y);
        }

        /// <summary>
        /// 绘制左对齐文字
        /// </summary>
        private float DrawLeftAlignedText(string text, Font font, Color color, float xPercent, float y)
        {
            if (string.IsNullOrEmpty(text)) return y;

            float x = _config.Width * xPercent;
            _graphics.DrawString(text, font, new SolidBrush(color), x, y);
            return y + font.Height + 5; // 返回下一行的Y坐标
        }

        /// <summary>
        /// 绘制证书内容
        /// </summary>
        private void DrawContent()
        {
            float currentY = _config.Height * _config.ContentY;
            float leftX = 0.2f; // 内容左对齐起始位置（宽度的20%）

            // 绘制描述
            if (!string.IsNullOrEmpty(_config.Description))
            {
                currentY = DrawLeftAlignedText(_config.Description, _config.ContentFont, _config.TextColor, leftX, currentY);
                currentY += 10; // 增加行间距
            }

            // 绘制身份证号
            if (!string.IsNullOrEmpty(_config.IdNumber))
            {
                currentY = DrawLeftAlignedText($"身份证号: {_config.IdNumber}", _config.ContentFont, _config.TextColor, leftX, currentY);
            }

            // 绘制证书编号
            if (!string.IsNullOrEmpty(_config.CertificateNumber))
            {
                currentY = DrawLeftAlignedText($"证书编号: {_config.CertificateNumber}", _config.ContentFont, _config.TextColor, leftX, currentY);
            }

            // 绘制颁发日期
            currentY = DrawLeftAlignedText($"颁发日期: {_config.IssueDate}", _config.ContentFont, _config.TextColor, leftX, currentY);
        }

        /// <summary>
        /// 绘制页脚
        /// </summary>
        private void DrawFooter()
        {
            float currentY = _config.Height * _config.FooterY;

            // 绘制颁发机构
            if (!string.IsNullOrEmpty(_config.Issuer))
            {
                DrawCenteredText($"颁发机构: {_config.Issuer}", _config.FooterFont, _config.TextColor, 0.5f, currentY);
                currentY += _config.FooterFont.Height + 5;
            }

            // 绘制版权信息
            DrawCenteredText("本证书受法律保护，伪造必究", _config.FooterFont, Color.Gray, 0.5f, currentY);
        }

        /// <summary>
        /// 绘制简单的印章
        /// </summary>
        private void DrawSimpleSeal()
        {
            int sealSize = (int)(Math.Min(_config.Width, _config.Height) * _config.SealSize);
            int centerX = (int)(_config.Width * _config.SealX);
            int centerY = (int)(_config.Height * _config.SealY);

            // 绘制印章外圈
            using (var brush = new SolidBrush(Color.FromArgb(100, 255, 0, 0))) // 半透明红色
            using (var pen = new Pen(Color.Red, 2))
            {
                _graphics.FillEllipse(brush, centerX - sealSize / 2, centerY - sealSize / 2, sealSize, sealSize);
                _graphics.DrawEllipse(pen, centerX - sealSize / 2, centerY - sealSize / 2, sealSize, sealSize);
            }

            // 绘制印章文字
            if (!string.IsNullOrEmpty(_config.Issuer))
            {
                using (var font = new Font("宋体", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Red))
                {
                    DrawTextOnArc(_config.Issuer, font, brush, centerX, centerY, sealSize * 0.7f);
                }
            }

            // 绘制五角星
            DrawStar(centerX, centerY, sealSize / 5, Color.Yellow);
        }

        /// <summary>
        /// 绘制弧形文字
        /// </summary>
        private void DrawTextOnArc(string text, Font font, Brush brush, int centerX, int centerY, float radius)
        {
            if (string.IsNullOrEmpty(text)) return;

            float totalAngle = 180; // 文字分布的总角度
            float startAngle = 180 - totalAngle / 2; // 起始角度
            float anglePerChar = totalAngle / (text.Length - 1);

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                float angle = (startAngle + i * anglePerChar) * (float)Math.PI / 180;

                // 计算字符位置
                float x = centerX + (float)Math.Cos(angle) * radius;
                float y = centerY - (float)Math.Sin(angle) * radius;

                // 保存当前绘图状态
                GraphicsState state = _graphics.Save();
                // 旋转文字以适应弧形
                _graphics.TranslateTransform(x, y);
                _graphics.RotateTransform((startAngle + i * anglePerChar) - 90);

                // 绘制字符
                _graphics.DrawString(c.ToString(), font, brush, -_graphics.MeasureString(c.ToString(), font).Width / 2, 0);

                // 恢复绘图状态
                _graphics.Restore(state);
            }
        }

        /// <summary>
        /// 绘制五角星
        /// </summary>
        private void DrawStar(int centerX, int centerY, int radius, Color color)
        {
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                float outerRadius = radius;
                float innerRadius = radius / 2.5f;
                float angle = (float)(Math.PI / 2); // 从顶部开始

                // 绘制五角星的点
                for (int i = 0; i < 5; i++)
                {
                    // 外点
                    float x = centerX + (float)Math.Cos(angle) * outerRadius;
                    float y = centerY - (float)Math.Sin(angle) * outerRadius;

                    if (i == 0)
                        path.AddLine(x, y, x, y); // 起始点
                    else
                        path.AddLine(x, y, path.PathPoints[path.PathPoints.Length - 1].X,
                                    path.PathPoints[path.PathPoints.Length - 1].Y);

                    // 旋转到下一个内点
                    angle += (float)(Math.PI * 2 / 10);

                    // 内点
                    x = centerX + (float)Math.Cos(angle) * innerRadius;
                    y = centerY - (float)Math.Sin(angle) * innerRadius;
                    path.AddLine(x, y, path.PathPoints[path.PathPoints.Length - 1].X,
                                path.PathPoints[path.PathPoints.Length - 1].Y);

                    // 旋转到下一个外点
                    angle += (float)(Math.PI * 2 / 10);
                }

                path.CloseAllFigures();
                _graphics.FillPath(brush, path);
            }
        }

        /// <summary>
        /// 保存证书到文件
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="format">图片格式</param>
        public void SaveToFile(string path, ImageFormat format)
        {
            using (var bmp = Generate())
            {
                bmp.Save(path, format);
            }
        }

        /// <summary>
        /// 将证书转换为Base64字符串
        /// </summary>
        /// <param name="format">图片格式</param>
        /// <returns>Base64字符串</returns>
        public string ToBase64String(ImageFormat format)
        {
            using (var bmp = Generate())
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, format);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放资源的实际实现
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                // 释放托管资源
                _certificate?.Dispose();
                _graphics?.Dispose();
            }

            _disposed = true;
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~CertificateGenerator()
        {
            Dispose(false);
        }
    }
}
