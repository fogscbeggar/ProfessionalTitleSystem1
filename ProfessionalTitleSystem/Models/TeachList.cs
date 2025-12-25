using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 执教经历表
    /// </summary>
    [Table("teachlist", Schema = "dbo")]
    public class TeachList
    {
        /// <summary>
        /// 执教经历ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateOnly? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [MaxLength(100)]
        public string? OrgName { get; set; }

        /// <summary>
        /// 职务
        /// </summary>
        [MaxLength(100)]
        public string? Position { get; set; }

        /// <summary>
        /// 上课科目（TEXT类型）
        /// </summary>
        public string? Subjects { get; set; }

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