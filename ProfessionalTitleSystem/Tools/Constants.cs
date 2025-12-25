using ProfessionalTitleSystem.Data;

namespace ProfessionalTitleSystem.Tools
{
    public sealed class Constants
    {
        private const string _gender = "男女";
        private static List<string> _studyYear = new List<string>() { "全日制", "非全日制", "网络教育" };
        public static string Gender
        {
            get
            {
                return _gender;
            }
        }

        public static List<string> StudyYear
        {
            get
            {
                return _studyYear;
            }
        }
    }
}
