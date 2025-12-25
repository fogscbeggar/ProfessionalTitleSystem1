using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 工作经历模型
    /// </summary>
    [Table("worklist")]
    public class WorkList
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 工作单位
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string OrgName { get; set; }

        /// <summary>
        /// 职务
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Position { get; set; }

        /// <summary>
        /// 主要职责
        /// </summary>
        public string? Duties { get; set; }

        /// <summary>
        /// 所在部门
        /// </summary>
        public string? WorkDept { get; set; }

        /// <summary>
        /// 证明材料地址
        /// </summary>
        [MaxLength(250)]
        public string? Attachment { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// 导航属性：用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual UserList User { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateDat { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateDat { get; set; } = DateTime.Now;
    }
}
