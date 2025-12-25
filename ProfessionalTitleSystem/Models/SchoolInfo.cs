using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 院校信息表
    /// </summary>
    [Table("schoolInfo")]
    public class SchoolInfo
    {
        /// <summary>
        /// 院校ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SchoolId { get; set; }

        /// <summary>
        /// 院校名称（唯一）
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string SchoolName { get; set; } = string.Empty;

        /// <summary>
        /// 院校地址
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string SchoolAddr { get; set; } = string.Empty;

        /// <summary>
        /// 关联事业部ID（外键，关联businessDept，删除时设为NULL）
        /// </summary>
        public int? BusinessId { get; set; }

        /// <summary>
        /// 关联事业部（导航属性）
        /// </summary>
        [ForeignKey(nameof(BusinessId))]
        public BusinessDept? BusinessDept { get; set; }
    }
}