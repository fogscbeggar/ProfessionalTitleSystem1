using System;
using System.Security.Cryptography;
using System.Text;

namespace ProfessionalTitleSystem.Tools
{
    public static class SecurePasswordHasher
    {
        // 盐值长度（推荐16字节）
        private const int SaltSize = 16;
        // 哈希结果长度（推荐32字节）
        private const int HashSize = 32;
        // 迭代次数（值越大越安全，但性能消耗越高，推荐10000+）
        private const int Iterations = 10000;

        /// <summary>
        /// 加密密码（包含随机盐值）
        /// </summary>
        public static string Hash(string password)
        {
            // 生成随机盐值
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetBytes(salt);

                // 计算哈希
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] hash = pbkdf2.GetBytes(HashSize);

                    // 组合盐值和哈希结果（格式：盐值 + 哈希）
                    byte[] hashBytes = new byte[SaltSize + HashSize];
                    Array.Copy(salt, 0, hashBytes, 0, SaltSize);
                    Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

                    // 转换为Base64字符串存储
                    return Convert.ToBase64String(hashBytes);
                }
            }
        }

        /// <summary>
        /// 验证密码
        /// </summary>
        public static bool Verify(string password, string hashedPassword)
        {
            // 解析存储的哈希（盐值 + 哈希）
            byte[] hashBytes = Convert.FromBase64String(hashedPassword);
            byte[] salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

            // 用相同的盐值和参数计算哈希
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // 对比计算出的哈希与存储的哈希
                for (int i = 0; i < HashSize; i++)
                {
                    if (hashBytes[SaltSize + i] != hash[i])
                        return false;
                }
                return true;
            }
        }
    }
}
    