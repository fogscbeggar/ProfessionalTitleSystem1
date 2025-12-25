using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.IO;
using System.Threading.Tasks;

/// <summary>
/// 依赖安装
/// Install-Package SixLabors.ImageSharp
/// </summary>
public class ImageSharpPhotoValidator
{
    // 1寸照片标准尺寸(像素)：295×413，允许±5像素误差
    private const int MinWidth = 290;
    private const int MaxWidth = 300;
    private const int MinHeight = 408;
    private const int MaxHeight = 418;
    
    // 白色阈值 (RGB值在240以上视为白色)
    private const byte WhiteThreshold = 240;
    
    // 边缘检测区域宽度(像素)
    private const int EdgeDetectionWidth = 20;

    /// <summary>
    /// 验证照片是否为1寸白底JPG
    /// </summary>
    /// <param name="fileStream">照片文件流</param>
    /// <param name="errorMessage">验证失败时的错误信息</param>
    /// <returns>验证成功返回true，否则返回false</returns>
    public async Task<bool> IsValid1InchWhiteBackgroundJpgAsync(Stream fileStream, string errorMessage)
    {
        errorMessage = string.Empty;
        
        try
        {
            // 保存流位置以便后续重新读取
            long originalPosition = fileStream.Position;
            
            // 验证文件格式是否为JPG
            if (!await IsJpegFormatAsync(fileStream, errorMessage))
            {
                return false;
            }
            
            // 重置流位置
            fileStream.Position = originalPosition;
            
            // 使用ImageSharp加载图片
            using (var image = await Image.LoadAsync<Rgba32>(fileStream))
            {
                // 验证尺寸是否符合1寸照片标准
                if (!IsValidSize(image.Width, image.Height, out errorMessage))
                {
                    return false;
                }
                
                // 验证背景是否为白色
                if (!IsWhiteBackground(image, out errorMessage))
                {
                    return false;
                }
            }
            
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = $"图片处理错误: {ex.Message}";
            return false;
        }
    }

    /// <summary>
    /// 验证文件是否为JPG格式
    /// </summary>
    private async Task<bool> IsJpegFormatAsync(Stream stream, string errorMessage)
    {
        errorMessage = string.Empty;
        
        // 读取文件头信息
        byte[] header = new byte[4];
        int bytesRead = await stream.ReadAsync(header, 0, 4);
        
        if (bytesRead < 4)
        {
            errorMessage = "文件太小，无法识别格式";
            return false;
        }
        
        // JPG文件头标识: FF D8 FF E0 或 FF D8 FF E1 等
        bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF && 
                      (header[3] == 0xE0 || header[3] == 0xE1 || header[3] == 0xE8);
        
        if (!isJpeg)
        {
            errorMessage = "照片必须是JPG格式";
            return false;
        }
        
        return true;
    }

    /// <summary>
    /// 验证图片尺寸是否符合1寸照片标准
    /// </summary>
    private bool IsValidSize(int width, int height, out string errorMessage)
    {
        errorMessage = string.Empty;
        
        if (width < MinWidth || width > MaxWidth || height < MinHeight || height > MaxHeight)
        {
            errorMessage = $"照片尺寸不符合1寸标准（应在{MinWidth}×{MinHeight}至{MaxWidth}×{MaxHeight}像素之间），当前尺寸为{width}×{height}像素";
            return false;
        }
        
        return true;
    }

    /// <summary>
    /// 验证图片背景是否为白色
    /// </summary>
    private bool IsWhiteBackground(Image<Rgba32> image, out string errorMessage)
    {
        errorMessage = string.Empty;
        
        int width = image.Width;
        int height = image.Height;
        
        // 检查边缘区域是否为白色
        // 检查顶部边缘
        if (!IsEdgeWhite(image, 0, 0, width, EdgeDetectionWidth))
        {
            errorMessage = "照片背景不是纯白色";
            return false;
        }
        
        // 检查底部边缘
        if (!IsEdgeWhite(image, 0, height - EdgeDetectionWidth, width, EdgeDetectionWidth))
        {
            errorMessage = "照片背景不是纯白色";
            return false;
        }
        
        // 检查左侧边缘
        if (!IsEdgeWhite(image, 0, 0, EdgeDetectionWidth, height))
        {
            errorMessage = "照片背景不是纯白色";
            return false;
        }
        
        // 检查右侧边缘
        if (!IsEdgeWhite(image, width - EdgeDetectionWidth, 0, EdgeDetectionWidth, height))
        {
            errorMessage = "照片背景不是纯白色";
            return false;
        }
        
        return true;
    }

    /// <summary>
    /// 检查指定区域是否为白色
    /// </summary>
    private bool IsEdgeWhite(Image<Rgba32> image, int x, int y, int width, int height)
    {
        // 对边缘区域进行采样检查（间隔5像素采样，提高性能）
        for (int i = x; i < x + width; i += 5)
        {
            // 确保不超出图片宽度
            if (i >= image.Width)
                continue;
                
            for (int j = y; j < y + height; j += 5)
            {
                // 确保不超出图片高度
                if (j >= image.Height)
                    continue;
                    
                // 获取像素颜色
                Rgba32 pixel = image[i, j];
                
                // 检查RGB值是否都在白色阈值以上
                // 考虑到可能存在的轻微压缩失真，设置了一定的容差
                if (pixel.R < WhiteThreshold || pixel.G < WhiteThreshold || pixel.B < WhiteThreshold)
                {
                    return false;
                }
            }
        }
        
        return true;
    }
}
