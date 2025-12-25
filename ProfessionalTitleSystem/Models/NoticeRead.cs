using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 公告已阅读表
    /// </summary>
    [Table("noticeread")]
    public class NoticeRead
    {
        /// <summary>
        /// 记录ID（自增主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 关联公告ID（外键，关联noticelist）
        /// </summary>
        public int? NoticeId { get; set; }

        /// <summary>
        /// 关联公告（导航属性）
        /// </summary>
        [ForeignKey(nameof(NoticeId))]
        public NoticeList? Notice { get; set; }

        /// <summary>
        /// 关联用户ID（外键，关联userlist）
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// 关联用户（导航属性）
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public UserList? User { get; set; }

        /// <summary>
        /// 阅读状态（0-未读，1-已读，默认：0）
        /// </summary>
        public int? ReadStat { get; set; } = 0;

        /// <summary>
        /// 阅读日期（默认：当前时间）
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? ReadDate { get; set; }
    }
}