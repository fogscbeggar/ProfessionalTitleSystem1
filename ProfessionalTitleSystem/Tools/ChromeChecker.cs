using Microsoft.Win32;
using System.Diagnostics;

namespace ProfessionalTitleSystem.Tools
{
    public class ChromeChecker
    {
        /// <summary>
        /// 检查是否安装了Google Chrome浏览器
        /// </summary>
        /// <returns>返回Chrome可执行文件路径，未安装则返回null</returns>
        public static string GetChromeInstallationPath()
        {
            // 从注册表检查Chrome安装路径（64位系统）
            var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe");

            // 如果在64位注册表未找到，检查32位注册表
            if (key == null)
            {
                key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe");
            }

            // 从注册表获取路径
            if (key != null)
            {
                var path = key.GetValue(string.Empty) as string;
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    return path;
                }
            }

            // 检查常见安装路径
            string[] commonPaths = new[]
            {
            @"C:\Program Files\Google\Chrome\Application\chrome.exe",
            @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                         @"Google\Chrome\Application\chrome.exe")
        };

            foreach (var path in commonPaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            // 未找到Chrome
            return null;
        }

        /// <summary>
        /// 检查并打开Google Chrome浏览器
        /// </summary>
        /// <param name="url">要打开的网址，默认为Google首页</param>
        /// <returns>是否成功打开成功</returns>
        public static bool OpenChrome(string url = "/Home")
        {
            try
            {
                string chromePath = GetChromeInstallationPath();

                if (string.IsNullOrEmpty(chromePath))
                {
                    Console.WriteLine("未检测到Google Chrome浏览器");
                    return false;
                }

                // 启动Chrome
                Process.Start(new ProcessStartInfo
                {
                    FileName = chromePath,
                    Arguments = url,
                    UseShellExecute = true
                });

                Console.WriteLine("Google Chrome已成功打开");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"打开Chrome时发生错误: {ex.Message}");
                return false;
            }
        }
    }
}
