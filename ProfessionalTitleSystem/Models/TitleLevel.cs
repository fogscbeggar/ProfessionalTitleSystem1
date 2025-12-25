using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 职称级别模型（如初级、中级、高级等）
    /// </summary>
    [Table("titlelevels")]
    public class TitleLevel
    {
        /// <summary>
        /// 级别ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LevelId { get; set; }

        /// <summary>
        /// 级别名称
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string LevelName { get; set; }

        /// <summary>
        /// 职称类型（1教师，2班主任，3机房管理）
        /// </summary>
        [Required]
        [Range(1, 3, ErrorMessage = "职称类型只能是1、2或3")]
        public int PosterType { get; set; } = 1;

        /// <summary>
        /// 级别描述
        /// </summary>
        public string? Info { get; set; }

        /// <summary>
        /// 级别排序
        /// </summary>
        [Required]
        public int LevelOrder { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateDat { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdateDat { get; set; } = DateTime.Now;
    }
}
