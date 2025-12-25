using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    [Table("craftsmanTitle")]
    public class CraftsmanTitle
    {
        /// <summary>
        /// 工匠ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CraftsmanId { get; set; }

        /// <summary>
        /// 工匠职称名称
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string CraftsmanName { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Required]
        public int craftsmanorder { get; set; } = 0;
    }
}
