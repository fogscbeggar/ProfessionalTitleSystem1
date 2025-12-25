using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProfessionalTitleSystem.Tools
{
    [Serializable]
    public class ReturnJsonMessage
    {
        public int code = 0;
        public string msg="发生错误！";
        public bool stat = false;
        public string content = "无内容";
    }
}