using System.Security.Cryptography;
using System.Text;

namespace ProfessionalTitleSystem.Tools
{
    public static class MD5Helper
    {
        /// <summary>
        /// 计算字符串的 MD5 哈希值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>MD5 哈希的十六进制字符串</returns>
        public static string ComputeMD5(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 转换为十六进制字符串
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        /// <summary>
        /// 计算文件的 MD5 哈希值
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件的 MD5 哈希值</returns>
        public static string ComputeFileMD5(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException("文件不存在", filePath);

            using (var md5 = MD5.Create())
            using (var stream = System.IO.File.OpenRead(filePath))
            {
                byte[] hashBytes = md5.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
