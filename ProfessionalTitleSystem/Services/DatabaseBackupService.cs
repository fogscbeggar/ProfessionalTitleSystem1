using Microsoft.Extensions.Configuration;
using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace ProfessionalTitleSystem.Services
{
    /// <summary>
    /// SQL Server数据库备份服务
    /// </summary>
    public class DatabaseBackupService : IDatabaseBackupService
    {
        private readonly string _connectionString;
        private readonly string _backupPath;
        private readonly int _keepDays;

        /// <summary>
        /// 构造函数
        /// </summary>
        public DatabaseBackupService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SqlServerConnection");
            _backupPath = configuration["BackupSettings:BackupPath"];
            _keepDays = int.TryParse(configuration["BackupSettings:KeepDays"], out int days) ? days : 30;
            
            // 确保备份目录存在
            EnsureBackupDirectoryExists();
        }

        /// <summary>
        /// 备份数据库
        /// </summary>
        public BackupResult BackupDatabase(string databaseName)
        {
            try
            {
                // 确保备份目录存在
                EnsureBackupDirectoryExists();

                // 生成备份文件名：数据库名_日期时间.bak
                var fileName = $"{databaseName}_{DateTime.Now:yyyyMMddHHmmss}.bak";
                var filePath = Path.Combine(_backupPath, fileName);

                // SQL备份命令
                var sql = $"BACKUP DATABASE [{databaseName}] TO DISK = '{filePath}' WITH INIT";

                // 执行备份命令
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // 清理旧备份
                CleanupOldBackups();

                return new BackupResult
                {
                    Success = true,
                    Message = $"数据库备份成功，文件：{fileName}",
                    BackupFilePath = filePath
                };
            }
            catch (Exception ex)
            {
                return new BackupResult
                {
                    Success = false,
                    Message = $"备份失败：{ex.Message}"
                };
            }
        }

        /// <summary>
        /// 确保备份目录存在
        /// </summary>
        private void EnsureBackupDirectoryExists()
        {
            if (!Directory.Exists(_backupPath))
            {
                Directory.CreateDirectory(_backupPath);
            }
        }

        /// <summary>
        /// 清理旧备份
        /// </summary>
        private void CleanupOldBackups()
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-_keepDays);
                var backupFiles = Directory.GetFiles(_backupPath, "*.bak");

                foreach (var file in backupFiles)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        fileInfo.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录清理失败日志
                Console.WriteLine($"清理旧备份失败: {ex.Message}");
            }
        }
    }
}
    