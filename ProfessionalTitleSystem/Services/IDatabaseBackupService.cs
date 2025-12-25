using System;

namespace ProfessionalTitleSystem.Services
{
    /// <summary>
    /// 数据库备份服务接口
    /// </summary>
    public interface IDatabaseBackupService
    {
        /// <summary>
        /// 备份数据库
        /// </summary>
        /// <param name="databaseName">数据库名称</param>
        /// <returns>备份结果</returns>
        BackupResult BackupDatabase(string databaseName);
    }

    /// <summary>
    /// 备份结果模型
    /// </summary>
    public class BackupResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 备份文件路径
        /// </summary>
        public string BackupFilePath { get; set; }
    }
}
    