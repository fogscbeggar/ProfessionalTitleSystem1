namespace ProfessionalTitleSystem.Models
{
    //页面数据模型
    public class PageData
    {
        public UserList User { get; set; }
        public List<BusinessDept> BusinessDeptList { get; set; }
        public string BusinessDeptListJson { get; set; }
        public List<SchoolInfo> SchoolInfoList { get; set; }
        public string SchoolInfoListJson { get; set; }
        public List<Poster> PosterList { get; set; }
        public string PosterListJson { get; set; }
        public List<Department> DepartmentList { get; set; }
        public string DepartmentListJson { get; set; }
        public List<Poster> OtherPosterList { get; set; }
        public string OtherPosterListJson { get; set; }
        public List<EducationList> EduList { get; set; }
        public string EduListJson { get; set; }
        public List<WorkList> WorkList { get; set; }
        public string WorkListJson { get; set; }
        public List<TeachList> TeachList { get; set; }
        public string TeachListJson { get; set; }

    }
}
