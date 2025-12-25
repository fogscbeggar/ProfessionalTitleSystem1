using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessionalTitleSystem.Models
{
    /// <summary>
    /// 证书存储模型类，对应数据库中的CertificateStorage表
    /// </summary>
    [Table("CertificateStorage")]
    public class CertificateStorage
    {
        /// <summary>
        /// 证书唯一标识（主键）
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CertificateID { get; set; }

        /// <summary>
        /// 证书名称
        /// </summary>
        [Required(ErrorMessage = "证书名称不能为空")]
        [MaxLength(100, ErrorMessage = "证书名称长度不能超过100个字符")]
        public string CertificateName { get; set; }

        /// <summary>
        /// 证书类型
        /// </summary>
        [Required(ErrorMessage = "证书类型不能为空")]
        [MaxLength(50, ErrorMessage = "证书类型长度不能超过50个字符")]
        public string CertificateType { get; set; }

        /// <summary>
        /// 证书编号（官方唯一）
        /// </summary>
        [Required(ErrorMessage = "证书编号不能为空")]
        [MaxLength(50, ErrorMessage = "证书编号长度不能超过50个字符")]
        public string CertificateNumber { get; set; }

        /// <summary>
        /// 发证机构
        /// </summary>
        [Required(ErrorMessage = "发证机构不能为空")]
        [MaxLength(100, ErrorMessage = "发证机构名称长度不能超过100个字符")]
        public string IssuingAuthority { get; set; }

        /// <summary>
        /// 获得日期
        /// </summary>
        [Required(ErrorMessage = "获得日期不能为空")]
        [Display(Name = "获得日期")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        /// <summary>
        /// 有效期至（null表示长期有效）
        /// </summary>
        [Display(Name = "有效期至")]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        /// <summary>
        /// 证书持有者ID（关联用户表）
        /// </summary>
        [Required(ErrorMessage = "持有者ID不能为空")]
        public int HolderID { get; set; }

        /// <summary>
        /// 持有者姓名
        /// </summary>
        [Required(ErrorMessage = "持有者姓名不能为空")]
        [MaxLength(50, ErrorMessage = "持有者姓名长度不能超过50个字符")]
        public string HolderName { get; set; }

        /// <summary>
        /// 证书描述
        /// </summary>
        [MaxLength(500, ErrorMessage = "证书描述长度不能超过500个字符")]
        public string Description { get; set; }

        /// <summary>
        /// 证书文件存储路径
        /// </summary>
        [MaxLength(255, ErrorMessage = "文件路径长度不能超过255个字符")]
        public string FilePath { get; set; }

        /// <summary>
        /// 证书文件名称
        /// </summary>
        [MaxLength(100, ErrorMessage = "文件名称长度不能超过100个字符")]
        public string FileName { get; set; }

        /// <summary>
        /// 文件格式（如：pdf、jpg等）
        /// </summary>
        [MaxLength(20, ErrorMessage = "文件格式长度不能超过20个字符")]
        public string FileFormat { get; set; }

        /// <summary>
        /// 文件大小（单位：KB）
        /// </summary>
        public int? FileSize { get; set; }

        /// <summary>
        /// 证书状态（1正常、0过期、2吊销等）
        /// </summary>
        [Required]
        public int Status { get; set; } = 1;

        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public string UserId { get; set; }

        /// <summary>
        /// 录入时间
        /// </summary>
        [Display(Name = "录入时间")]
        [DataType(DataType.DateTime)]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后更新时间
        /// </summary>
        [Display(Name = "最后更新时间")]
        [DataType(DataType.DateTime)]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 备注信息
        /// </summary>
        [MaxLength(500, ErrorMessage = "备注信息长度不能超过500个字符")]
        public string Remarks { get; set; }

        // 无参构造函数
        public CertificateStorage() { }

        // 常用字段构造函数
        public CertificateStorage(string certificateName, string certificateType,
                                 string certificateNumber, string issuingAuthority,
                                 DateTime issueDate, int holderID, string holderName)
        {
            CertificateName = certificateName;
            CertificateType = certificateType;
            CertificateNumber = certificateNumber;
            IssuingAuthority = issuingAuthority;
            IssueDate = issueDate;
            HolderID = holderID;
            HolderName = holderName;
            // 其他字段使用默认值
        }

        /// <summary>
        /// 判断证书是否过期
        /// </summary>
        /// <returns>如果过期返回true，否则返回false</returns>
        public bool IsExpired()
        {
            // 有有效期且当前时间已超过有效期，并且状态是正常的
            return ExpiryDate.HasValue && DateTime.Now > ExpiryDate.Value && Status == 1;
        }
    }
}
