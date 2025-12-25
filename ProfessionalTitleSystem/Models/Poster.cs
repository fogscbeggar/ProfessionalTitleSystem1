using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 岗位信息模型（包含兼职岗位）
    /// </summary>
    [Table("poster")]
    public class Poster
    {
        /// <summary>
        /// 岗位ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PosterId { get; set; }

        /// <summary>
        /// 岗位名称
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string PosterName { get; set; }

        /// <summary>
        /// 岗位类型
        /// </summary>
        [Required]
        public int PosterType { get; set; } = 1;
    }
}
