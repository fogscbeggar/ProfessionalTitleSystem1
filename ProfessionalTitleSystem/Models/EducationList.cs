using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 学习经历表
    /// </summary>
    [Table("educationlist")]
    public class EducationList
    {
        /// <summary>
        /// 学习经历ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 学历层次（约束：博士/硕士/本科/大专/高中/中专，默认：本科）
        /// </summary>
        [Required]
        [MaxLength(10)]
        [RegularExpression("^(博士|硕士|本科|大专|高中|中专)$", ErrorMessage = "学历层次仅支持：博士、硕士、本科、大专、高中、中专")]
        public string EducationLevel { get; set; } = "本科";

        [MaxLength(10)]
        public string EducationName { get; set;}

        /// <summary>
        /// 学位（约束：博士/硕士/学士/无，默认：无）
        /// </summary>
        [MaxLength(10)]
        [RegularExpression("^(博士|硕士|学士|无)$", ErrorMessage = "学位仅支持：博士、硕士、学士、无")]
        public string Degree { get; set; } = "无";

        /// <summary>
        /// 专业
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Major { get; set; } = string.Empty;

        /// <summary>
        /// 毕业院校
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string School { get; set; } = string.Empty;

        /// <summary>
        /// 年制（1-全日制，2-非全日制，3-网络教育，默认：1）
        /// </summary>
        public int StudyYear { get; set; } = 1;

        /// <summary>
        /// 入学日期
        /// </summary>
        [Required]
        public DateOnly AdmissionDate { get; set; } // Date类型映射为DateOnly（.NET 6+）

        /// <summary>
        /// 毕业日期
        /// </summary>
        [Required]
        public DateOnly GraduationDate { get; set; }

        /// <summary>
        /// 毕业证书名称
        /// </summary>
        [MaxLength(250)]
        public string? CertificateTitle { get; set; }

        /// <summary>
        /// 毕业证书编号
        /// </summary>
        [MaxLength(50)]
        public string? CertificateNumber { get; set; }

        /// <summary>
        /// 毕业证书文件地址
        /// </summary>
        [MaxLength(250)]
        public string[]? CertificateFilePath { get; set; }

        /// <summary>
        /// 学位证书名称
        /// </summary>
        [MaxLength(50)]
        public string? DegreeTitle { get; set; }

        /// <summary>
        /// 学位证书编号
        /// </summary>
        [MaxLength(50)]
        public string? DegreeNumber { get; set; }

        /// <summary>
        /// 学位证书文件地址
        /// </summary>
        [MaxLength(250)]
        public string? DegreeFilePath { get; set; }

        /// <summary>
        /// 关联用户ID（外键，关联userlist）
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// 关联用户（导航属性）
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public UserList? User { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int ItemSort { get; set; } = 0;

        /// <summary>
        /// 创建时间（默认：当前时间）
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间（默认：当前时间）
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? UpdatedAt { get; set; }
    }
}