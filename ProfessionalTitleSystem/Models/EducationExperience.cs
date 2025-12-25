using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 学习经历实体类
    /// </summary>
    [Table("EducationExperience")]
    public class EducationExperience
    {
        /// <summary>
        /// 学习经历记录的唯一标识，自增主键
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 学校名称
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string SchoolName { get; set; }

        /// <summary>
        /// 学习类型（如：本科、硕士研究生等）
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string EducationType { get; set; }

        /// <summary>
        /// 专业
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Major { get; set; }

        /// <summary>
        /// 学习开始时间
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 学习结束时间
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        [DateGreaterThan("StartDate", ErrorMessage = "结束日期不能早于开始日期")]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 证书名称
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string CertificatesTitle { get; set; }

        /// <summary>
        /// 证书路径
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string CertificatesPath { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [MaxLength(500)]
        public string Remark { get; set; }

        /// <summary>
        /// 用户ID（外键）
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// 导航属性：关联的用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual UserList User { get; set; }
    }

    /// <summary>
    /// 自定义验证特性：确保结束日期晚于开始日期
    /// </summary>
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = (DateTime)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);
            if (property == null)
            {
                return new ValidationResult($"属性 {_comparisonProperty} 不存在");
            }

            var comparisonValue = (DateTime)property.GetValue(validationContext.ObjectInstance);

            if (currentValue < comparisonValue)
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
