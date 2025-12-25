using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 学习经历实体类
    /// </summary>
    [Table("EducationLevel")]
    public class EducationLevel
    {
        /// <summary>
        /// 学历ID，自增主键
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 学历名称
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string EducationName { get; set; }

        /// <summary>
        /// 学历代码
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string EducationCode { get; set; }

        /// <summary>
        /// 排序序号
        /// </summary>
        [Required]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 学历描述
        /// </summary>
        [MaxLength(200)]
        public string Description { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Required]
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Required]
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Required]
        public DateTime UpdatedTime { get; set; } = DateTime.Now;
    }
}
