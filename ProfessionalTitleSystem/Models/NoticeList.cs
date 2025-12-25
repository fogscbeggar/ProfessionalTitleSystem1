using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 公告列表
    /// </summary>
    [Table("noticelist")]
    public class NoticeList
    {
        /// <summary>
        /// 公告ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NoticeId { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        [Required]
        [MaxLength(250)]
        public string NoticeTitle { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容（TEXT类型）
        /// </summary>
        public string? NoticeContent { get; set; }

        /// <summary>
        /// 公告类型（未定义具体值，可根据业务扩展枚举）
        /// </summary>
        public int? NoticeType { get; set; }

        /// <summary>
        /// 附件个数（默认：0）
        /// </summary>
        public int IsAttachment { get; set; } = 0;

        /// <summary>
        /// 附件文件地址（多个用“,”隔开）
        /// </summary>
        public string? Attachment { get; set; }

        /// <summary>
        /// 是否置顶（默认：0）
        /// </summary>
        [Range(0,1)]
        public bool IsTop { get; set; } = false;

        /// <summary>
        /// 是否发布（默认：0）
        /// </summary>
        [Range(0, 1)]
        public bool IsPublished { get; set; } = false;

        /// <summary>
        /// 发布者ID（外键，关联userlist）
        /// </summary>
        [Required]
        public int PubUser { get; set; }

        /// <summary>
        /// 发布者（导航属性）
        /// </summary>
        [ForeignKey(nameof(PubUser))]
        public UserList? Publisher { get; set; }

        /// <summary>
        /// 状态（0-不显示，1-显示，默认：0）
        /// </summary>
        public int? Stat { get; set; } = 0;

        /// <summary>
        /// 群发布用户ID列表（多个用“,”隔开）
        /// </summary>
        public string? UserList { get; set; }

        /// <summary>
        /// 发布日期（默认：当前时间）
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? PubDate { get; set; }

        /// <summary>
        /// 更新时间（默认：当前时间）
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? UpdatedAt { get; set; }
    }
}