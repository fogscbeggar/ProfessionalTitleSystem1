using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 部门信息模型
    /// </summary>
    [Table("departments")]
    public class Department
    {
        /// <summary>
        /// 部门ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DeptId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string DeptName { get; set; }
    }
}
