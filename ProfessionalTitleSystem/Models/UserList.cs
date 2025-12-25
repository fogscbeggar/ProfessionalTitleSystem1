using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 申报人用户表模型（系统所有用户）
    /// </summary>
    [Table("userlist")]
    public class UserList
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string RealName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        [Required]
        [MaxLength(18)]
        public string IdCard { get; set; }

        /// <summary>
        /// 密码哈希（默认为身份证后6位）
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [MaxLength(2)]
        [RegularExpression("男|女|其他", ErrorMessage = "性别只能是'男'、'女'或'其他'")]
        public string Gender { get; set; } = "男";

        /// <summary>
        /// 所在事业部名称ID
        /// </summary>
        [Required]
        public int BusinessDeptId { get; set; }

        /// <summary>
        /// 导航属性：所在事业部名称
        /// </summary>
        [ForeignKey("BusinessDeptId")]
        public virtual BusinessDept BusinessDept { get; set; }

        /// <summary>
        /// 所在院校ID
        /// </summary>
        [Required]
        public int SchoolId { get; set; }

        /// <summary>
        /// 导航属性：所在院校
        /// </summary>
        [ForeignKey("SchoolId")]
        public virtual SchoolInfo SchoolInfo { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Required]
        [MaxLength(11)]
        public string Phone { get; set; }

        /// <summary>
        /// 入司日期
        /// </summary>
        public DateTime? JoinDate { get; set; }

        /// <summary>
        /// 聘用日期
        /// </summary>
        public DateTime? HireDate { get; set; }

        /// <summary>
        /// 岗位ID（默认为“教师”）
        /// </summary>
        public int PosterId { get; set; } = 1;

        /// <summary>
        /// 导航属性：岗位
        /// </summary>
        [ForeignKey("PosterId")]
        public virtual Poster Poster { get; set; }

        /// <summary>
        /// 兼职岗位ID
        /// </summary>
        public int? OtherPosterId { get; set; }

        /// <summary>
        /// 导航属性：兼职岗位
        /// </summary>
        [ForeignKey("OtherPosterId")]
        public virtual Poster OtherPoster { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public int DeptId { get; set; }

        /// <summary>
        /// 导航属性：所在部门
        /// </summary>
        [ForeignKey("DeptId")]
        public virtual Department Department { get; set; }


        /// <summary>
        /// 当前职称
        /// </summary>
        public int? LevelId { get; set; }

        /// <summary>
        /// 导航属性：职称
        /// </summary>
        [ForeignKey("LevelId")]
        public virtual TitleLevel TitleLevel { get; set; }


        /// <summary>
        /// 证书编号
        /// </summary>
        [MaxLength(50)]
        public string? CertificateNumber { get; set; }

        /// <summary>
        /// 证书编号
        /// </summary>
        public DateTime CertificateDate { get; set; } = DateTime.Now;

        /// <summary>
        /// 电子邮箱
        /// </summary>
        [MaxLength(100)]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        /// <summary>
        /// 姓名拼音
        /// </summary>
        [MaxLength(100)]
        public string? PinYin { get; set; }

        /// <summary>
        /// 1寸照片地址
        /// </summary>
        [MaxLength(250)]
        public string? HeadPic { get; set; }

        /// <summary>
        /// 籍贯
        /// </summary>
        [MaxLength(100)]
        public string? Place { get; set; }

        /// <summary>
        /// 家庭地址
        /// </summary>
        [MaxLength(255)]
        public string? UserAddress { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        [Required]
        [MaxLength(20)]
        [RegularExpression("管理员|申报人|单位审核员", ErrorMessage = "用户类型不正确")]
        public string UserType { get; set; } = "申报人";

        /// <summary>
        /// 状态
        /// </summary>
        [MaxLength(10)]
        [RegularExpression("正常|禁用", ErrorMessage = "状态只能是'正常'或'禁用'")]
        public string Stat { get; set; } = "正常";

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateDat { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateDat { get; set; } = DateTime.Now;

        /// <summary>
        /// 登录次数
        /// </summary>
        public int LoginCount { get; set; } = 0;

        /// <summary>
        /// 主要业绩
        /// </summary>
        public string? Performance { get; set; }

        /// <summary>
        /// 工作总结
        /// </summary>
        public string? WorkSummary { get; set; }
        
        /// <summary>
        /// 工匠职称id
        /// </summary>
        public int? CraftsmanId { get; set; }

    }
}
