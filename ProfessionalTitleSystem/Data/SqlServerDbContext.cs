using Microsoft.EntityFrameworkCore;
using ProfessionalTitleSystem.Models;

namespace ProfessionalTitleSystem.Data
{
    public class SqlServerDbContext : DbContext
    {
        // 构造函数接收配置选项
        public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options) : base(options)
        {
        }

        //事业部
        public DbSet<BusinessDept> BusinessDepts { get; set; }

        // 客户测试表
        public DbSet<Customer> Customers { get; set; }

        //部门
        public DbSet<Department> Departments { get; set; }

        //教育经历表
        public DbSet<EducationList> EducationLists { get; set; }

        //消息列表
        public DbSet<NoticeList> NoticeLists { get; set; }

        //消息列表
        public DbSet<NoticeRead> NoticeReads { get; set; }

        //岗位
        public DbSet<Poster> Posters { get; set; }

        //院校
        public DbSet<SchoolInfo> SchoolInfos { get; set; }

        //执教经历
        public DbSet<TeachList> TeachLists { get; set; }

        //职称表
        public DbSet<TitleLevel> TitleLevels { get; set; }

        //申报人
        public DbSet<UserList> UserLists { get; set; }

        //工作经历
        public DbSet<WorkList> WorkLists { get; set; }

        //工匠职称
        public DbSet<CraftsmanTitle> CraftsmanTitles { get; set; }

        //学历表
        public DbSet<EducationLevel> EducationLevels { get; set; }

    }
}
