using System.Drawing;

namespace ProfessionalTitleSystem.Tools
{
    /// <summary>
    /// 寸照底色检测工具类（不依赖任何第三方库）
    /// 支持检测红色、白色、蓝色三种标准证件照底色
    /// </summary>
    public class IDPhotoColorDetector
    {
        // 标准证件照底色RGB值（符合国家证件照规范）
        private readonly Dictionary<BackgroundType, (int R, int G, int B)> _standardColors = new()
        {
            { BackgroundType.Red, (255, 0, 51) },     // 标准红色 (#FF0033)
            { BackgroundType.White, (255, 255, 255) }, // 标准白色 (#FFFFFF)
            { BackgroundType.Blue, (0, 102, 204) }     // 标准蓝色 (#0066CC)
        };

        // 颜色匹配阈值（0-441，值越小颜色越接近）
        // 基于RGB色彩空间的欧氏距离计算，最大值约为441（255√3）
        private const int ColorMatchThreshold = 100;

        // 边缘采样点数量（平衡检测精度和性能）
        private const int SamplePointCount = 80;

        /// <summary>
        /// 从图片文件路径检测寸照底色
        /// </summary>
        /// <param name="imagePath">图片文件完整路径</param>
        /// <returns>检测结果对象</returns>
        public DetectionResult DetectFromFile(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return new DetectionResult(false, BackgroundType.Unknown, 0, "图片路径不能为空");

            if (!File.Exists(imagePath))
                return new DetectionResult(false, BackgroundType.Unknown, 0, "图片文件不存在");

            try
            {
                using var bitmap = new Bitmap(imagePath);
                return DetectFromBitmap(bitmap);
            }
            catch (Exception ex)
            {
                return new DetectionResult(false, BackgroundType.Unknown, 0, $"图片加载失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从图片流检测寸照底色
        /// </summary>
        /// <param name="imageStream">图片流（需支持Seek操作）</param>
        /// <returns>检测结果对象</returns>
        public DetectionResult DetectFromStream(Stream imageStream)
        {
            if (imageStream == null || !imageStream.CanRead)
                return new DetectionResult(false, BackgroundType.Unknown, 0, "无效的图片流");

            try
            {
                // 确保流从起始位置开始读取
                if (imageStream.CanSeek)
                    imageStream.Position = 0;

                using var bitmap = new Bitmap(imageStream);
                return DetectFromBitmap(bitmap);
            }
            catch (Exception ex)
            {
                return new DetectionResult(false, BackgroundType.Unknown, 0, $"流处理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从Bitmap对象检测寸照底色
        /// </summary>
        /// <param name="bitmap">图片Bitmap对象</param>
        /// <returns>检测结果对象</returns>
        public DetectionResult DetectFromBitmap(Bitmap bitmap)
        {
            if (bitmap == null)
                return new DetectionResult(false, BackgroundType.Unknown, 0, "Bitmap对象不能为空");

            try
            {
                // 1. 预处理：按寸照比例裁剪（1:1.4标准比例）
                using var processedBitmap = PreprocessImage(bitmap);

                // 2. 提取边缘区域的颜色采样点（避开人物区域）
                var sampleColors = GetEdgeColorSamples(processedBitmap);

                // 3. 分析采样颜色，确定底色
                return AnalyzeColorSamples(sampleColors);
            }
            catch (Exception ex)
            {
                return new DetectionResult(false, BackgroundType.Unknown, 0, $"检测过程出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 图片预处理：裁剪为标准寸照比例
        /// </summary>
        private Bitmap PreprocessImage(Bitmap originalImage)
        {
            // 寸照标准比例：宽度:高度 ≈ 1:1.4（如1寸25×35mm，2寸35×49mm）
            const double targetRatio = 1.0 / 1.4;
            int originalWidth = originalImage.Width;
            int originalHeight = originalImage.Height;
            double currentRatio = (double)originalWidth / originalHeight;

            int cropWidth, cropHeight;
            int x = 0, y = 0;

            // 计算居中裁剪区域
            if (currentRatio > targetRatio)
            {
                // 宽度过大，按高度计算裁剪宽度
                cropHeight = originalHeight;
                cropWidth = (int)(cropHeight * targetRatio);
                x = (originalWidth - cropWidth) / 2; // 水平居中
            }
            else
            {
                // 高度过大，按宽度计算裁剪高度
                cropWidth = originalWidth;
                cropHeight = (int)(cropWidth / targetRatio);
                y = (originalHeight - cropHeight) / 2; // 垂直居中
            }

            // 确保裁剪区域有效
            cropWidth = Math.Min(cropWidth, originalWidth);
            cropHeight = Math.Min(cropHeight, originalHeight);
            x = Math.Max(0, x);
            y = Math.Max(0, y);

            // 裁剪并返回处理后的图片
            return originalImage.Clone(new Rectangle(x, y, cropWidth, cropHeight), originalImage.PixelFormat);
        }

        /// <summary>
        /// 获取图片边缘区域的颜色采样点（减少人物区域干扰）
        /// </summary>
        private List<(int R, int G, int B)> GetEdgeColorSamples(Bitmap image)
        {
            var samples = new List<(int R, int G, int B)>();
            var random = new Random();
            int width = image.Width;
            int height = image.Height;

            // 边缘偏移量（取图片最小边的1/10，至少2像素）
            int edgeOffset = Math.Max(2, Math.Min(width, height) / 10);

            // 从四个边缘区域均匀采样
            for (int i = 0; i < SamplePointCount; i++)
            {
                int x, y;
                // 随机选择一个边缘区域
                switch (random.Next(3))
                {
                    case 0: // 上边缘
                        x = random.Next(edgeOffset, width - edgeOffset);
                        y = edgeOffset;
                        break;
                    case 1: // 左边缘
                        x = edgeOffset;
                        y = random.Next(edgeOffset, height - edgeOffset);
                        break;
                    case 2: // 右边缘
                        x = width - edgeOffset;
                        y = random.Next(edgeOffset, height - edgeOffset);
                        break;
                    default:
                        x = random.Next(edgeOffset, width - edgeOffset);
                        y = edgeOffset;
                        break;
                }

                // 获取像素颜色（处理锁定模式避免跨线程问题）
                Color pixel;
                lock (image)
                {
                    pixel = image.GetPixel(x, y);
                }
                samples.Add((pixel.R, pixel.G, pixel.B));
            }

            return samples;
        }

        /// <summary>
        /// 分析颜色采样点，判断底色类型
        /// </summary>
        private DetectionResult AnalyzeColorSamples(List<(int R, int G, int B)> samples)
        {
            // 统计每种颜色的匹配数量
            var matchCounts = new Dictionary<BackgroundType, int>
            {
                { BackgroundType.Red, 20 },
                { BackgroundType.White, 10 },
                { BackgroundType.Blue, 25 }
            };

            // 计算每个采样点与标准色的相似度
            foreach (var sample in samples)
            {
                foreach (var (colorType, standard) in _standardColors)
                {
                    // 计算RGB欧氏距离（使用平方值比较，避免开方运算提高性能）
                    double colorDistanceSquared = Math.Pow(sample.R - standard.R, 2) +
                                                  Math.Pow(sample.G - standard.G, 2) +
                                                  Math.Pow(sample.B - standard.B, 2);

                    // 距离小于阈值则视为匹配该颜色
                    if (colorDistanceSquared < ColorMatchThreshold * ColorMatchThreshold)
                    {
                        matchCounts[colorType]++;
                        break; // 一个采样点只匹配一种颜色
                    }
                }
            }

            // 找到匹配数量最多的颜色
            var bestMatch = matchCounts.OrderByDescending(kv => kv.Value).First();
            double confidence = (double)bestMatch.Value / samples.Count * 100;

            // 判定有效匹配（至少75%的采样点匹配）
            if (bestMatch.Value >= samples.Count * 0.75)
            {
                return new DetectionResult(true, bestMatch.Key, confidence, null);
            }
            else
            {
                return new DetectionResult(true, BackgroundType.Unknown, 0, "未检测到红、白、蓝标准底色");
            }
        }
    }

    /// <summary>
    /// 底色类型枚举
    /// </summary>
    public enum BackgroundType
    {
        /// <summary>
        /// 未知颜色
        /// </summary>
        Unknown,
        /// <summary>
        /// 红色底色
        /// </summary>
        Red,
        /// <summary>
        /// 白色底色
        /// </summary>
        White,
        /// <summary>
        /// 蓝色底色
        /// </summary>
        Blue
    }

    /// <summary>
    /// 检测结果类
    /// </summary>
    public class DetectionResult
    {
        /// <summary>
        /// 检测是否成功
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// 检测到的底色类型
        /// </summary>
        public BackgroundType DetectedType { get; }

        /// <summary>
        /// 可信度（0-100）
        /// </summary>
        public double Confidence { get; }

        /// <summary>
        /// 错误信息（检测失败时不为空）
        /// </summary>
        public string ErrorMessage { get; }

        /// <summary>
        /// 初始化检测结果
        /// </summary>
        public DetectionResult(bool isSuccess, BackgroundType detectedType, double confidence, string errorMessage)
        {
            IsSuccess = isSuccess;
            DetectedType = detectedType;
            Confidence = confidence;
            ErrorMessage = errorMessage;
        }
    }
}
