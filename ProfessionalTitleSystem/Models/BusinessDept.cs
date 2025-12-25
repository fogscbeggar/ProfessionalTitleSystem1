using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 事业部信息模型
    /// </summary>
    [Table("businessDept")]  // 映射数据库表名
    public class BusinessDept
    {
        /// <summary>
        /// 事业部ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // 对应数据库IDENTITY(1,1)
        public int BusinessId { get; set; }

        /// <summary>
        /// 事业部名称
        /// </summary>
        [Required(ErrorMessage = "事业部名称不能为空")]  // 对应NOT NULL约束
        [MaxLength(250, ErrorMessage = "事业部名称长度不能超过250个字符")]  // 对应VARCHAR(250)
        [Column("businessname")]  // 映射数据库字段名（若字段名与属性名不同时需要）
        public string BusinessName { get; set; }
    }
}
